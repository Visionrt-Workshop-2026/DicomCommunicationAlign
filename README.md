# Based off of DICOM_Communication_101
This is a modification of the the companion repo to chapter 4 in [The Varian API Handbook] https://github.com/VarianAPIs/DICOM_Communication_101/tree/master 

It demonstrates the basic DICOM communication methods of C-ECHO, C-FIND, and C-MOVE, when programming against the Varian DICOM services daemon.

DicomCommunicationAlign
------------------------
The script consists of three difference classes, where each class demonstrates a different DICOM command. These commands are CEcho, CFind, and CMove, which are the cornerstones of DICOM communication. They are enough to do most of the things you would need in a clinical setting. 

The first class demonstrates the CEcho command. The command CEcho is used to try and ping from your local computer to a DICOM node (usually referred to as daemon). The ping will either return success or failure, depending on your connection

The second class demonstrates the CFind command. When a connection is established to be working, CFind can be used to ask the remote node what DICOM files are available. 

The third class demonstrates the CMove command. When you have found what DICOM files you are looking for, a CMove command can be performed to ask the node to extract said files to another location, thereby MOVING the DICOM files.

Instructions of use
--------------------------
Start by downloading the script either through "download zip" or "open with visual studio" up in the right corner. Once you have it downloaded and placed somewhere on your computer, open the solution (file ending with .sln). Before the script can be run you have to download the DICOM library to be able to run DICOM commands. The easiest way is to use the function "Restore NuGet Packages" which should download any references missing in the solution. It can be found by right-clicking on the solution.
<img width="360" height="470" alt="image" src="https://github.com/user-attachments/assets/87fd1c64-2506-43c8-ae61-a987746d070b" />

If that does not work, try installing the the library from NuGet directly. If you don't know how to do that, you can follow these instructions: https://learn.microsoft.com/en-us/nuget/quickstart/install-and-use-a-package-in-visual-studio

The library needed for this script is EVILDICOM.

Running the script
---------------------
The script is now ready to run. When run it will go through each command, CEcho, CFind, and CMove, in that order. The user will be prompted to press any key to continue after each step. 

The script is preconfigured to perform a move the patient ALIGNRT_1 from one DICOM node to another. 

Some exercises for anyone who wants to play around with the commands.
1. Try sending other patients, available patients are ALIGNRT_1, ALIGNRT_2, ALIGNRT_3.
2. Try sending an already sent patient back to the original node.
3. Try saving the DICOM files to a folder using CMove. In CMoveTutorial2 are all the necessary commands to download DICOM files, except nothing else is preconfigured, which means it has to be configured by you.
4. Try sending a previously download DICOM file back to one of the DICOM nodes using CStore. A CStore demonstration is also included as a class, but needs to be configured to run. Try configuring it and run it.

The DICOM nodes will be open till the end of January for anyone who wants to try it out.

