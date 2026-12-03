using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;
using System.Runtime.InteropServices.ComTypes;

namespace FetchToAlignRT
{
    public static class AriaInterface
    {
        private static SqlConnection connection = null;

        public static void Connect()
        {
            //Fill out with approriate information about your Varian DB and username + password
            connection = new SqlConnection("data source = SLTVARDB4; initial catalog = VARIAN; persist security info = True; user id = ; password = ; Connection Timeout=5; MultipleActiveResultSets = True");

            connection.Open();
        }

        public static void Disconnect()
        {
            connection.Close();
        }

        public static DataTable Query(string queryString)
        {
            DataTable dataTable = new DataTable();
            try
            {
                SqlDataAdapter adapter = new SqlDataAdapter(queryString, connection) { MissingMappingAction = MissingMappingAction.Passthrough, MissingSchemaAction = MissingSchemaAction.Add };
                adapter.Fill(dataTable);
                adapter.Dispose();
            }
            catch (Exception exception)
            {
                MessageBox.Show(exception.Message, "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dataTable;
        }
        public static DataTable GetPatientsWithAlignTask()
        {
            Connect();
            DataTable datatable = AriaInterface.Query(@"SELECT DISTINCT
	                                                        Patient.PatientId
                                                        FROM
                                                            NonScheduledActivity WITH (NOLOCK),
                                                            Activity WITH (NOLOCK),
                                                            ActivityInstance WITH (NOLOCK),
                                                            Patient WITH (NOLOCK),
                                                        WHERE
	                                                        (Patient.PatientId LIKE '%19%' OR
	                                                        Patient.PatientId LIKE '%20%') AND
	                                                        NonScheduledActivity.PatientSer = Patient.PatientSer AND
	                                                        ActivityInstance.ActivityInstanceSer = NonScheduledActivity.ActivityInstanceSer AND
	                                                        Activity.ActivitySer = ActivityInstance.ActivitySer AND
	                                                        NonScheduledActivity.ObjectStatus != 'Deleted' AND
	                                                        NonScheduledActivity.NonScheduledActivityCode = 'Open' AND
	                                                        Activity.ActivityCode LIKE '%Kortkontroll%'
                                                            ");
            Disconnect();
            return datatable;
        }
        public static DataTable GetStructureSetAndPlanID(string patID)
        {
            Connect();
            DataTable datatable = AriaInterface.Query(@"SELECT DISTINCT
	                                                        PlanSetup.PlanSetupId,
	                                                        StructureSet.StructureSetId,
	                                                        PlanSetup.StatusDate,
                                                            RTPlan.RTPlanUID,
                                                            StructureSet.SOPInstanceUID

                                                        FROM
                                                            Course  WITH (NOLOCK),
                                                            PlanSetup WITH (NOLOCK),
                                                            Patient WITH (NOLOCK),
                                                            StructureSet WITH (NOLOCK),
                                                            RTPlan WITH (NOLOCK)
                                                        WHERE
	                                                        Patient.PatientId LIKE '" + patID + @"' AND
	                                                        Course.PatientSer = Patient.PatientSer AND
	                                                        PlanSetup.CourseSer = Course.CourseSer AND
	                                                        RTPlan.PlanSetupSer = PlanSetup.PlanSetupSer AND
	                                                        PlanSetup.StructureSetSer = StructureSet.StructureSetSer AND
	                                                        PlanSetup.Status = 'TreatApproval'
                                                            ");
            Disconnect();
            return datatable;
        }
        public static DataTable GetStructureSetRelatedToPlanID(string RTPlanUID)
        {
            Connect();
            DataTable datatable = AriaInterface.Query(@"SELECT DISTINCT
	                                                        StructureSet.StructureSetId,
                                                            StructureSet.SOPInstanceUID

                                                        FROM
                                                            PlanSetup WITH (NOLOCK),
                                                            StructureSet WITH (NOLOCK),
                                                            RTPlan WITH (NOLOCK)
                                                        WHERE
	                                                        RTPlan.RTPlanUID LIKE '" + RTPlanUID + @"' AND
	                                                        RTPlan.PlanSetupSer = PlanSetup.PlanSetupSer AND
	                                                        PlanSetup.StructureSetSer = StructureSet.StructureSetSer 
                                                            ");
            Disconnect();
            return datatable;
        }
    }
}