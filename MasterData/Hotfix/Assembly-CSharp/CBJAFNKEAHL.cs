using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public class CBJAFNKEAHL
{
	public static T BNPEMEPKKAM<T>(T MGCNDAHDHAM, string ALCNCMMKHFN, string MFCEGGHOCBO = "", string FDNCOLKPEFA = "")
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		FileStream fileStream = null;
		bool flag = false;
		try
		{
			if (File.Exists(ALCNCMMKHFN))
			{
				fileStream = new FileStream(ALCNCMMKHFN, FileMode.Open);
				flag = true;
			}
			if (flag)
			{
				MGCNDAHDHAM = (T)binaryFormatter.Deserialize(fileStream);
				fileStream.Close();
				if (MFCEGGHOCBO.Length > 0)
				{
					Debug.Log(MFCEGGHOCBO);
				}
				return MGCNDAHDHAM;
			}
			if (FDNCOLKPEFA.Length > 0)
			{
				Debug.Log(MFCEGGHOCBO);
			}
			return MGCNDAHDHAM;
		}
		catch (Exception message)
		{
			Debug.LogError(message);
			fileStream.Close();
			return default;
		}
	}

	public static void NHEKPBLPFAF<T>(T DMLAAAJAFLL, string ALCNCMMKHFN, string NNALGKNBCJB = "")
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		FileStream fileStream = null;
		try
		{
			fileStream = new FileStream(ALCNCMMKHFN, FileMode.Create);
			binaryFormatter.Serialize(fileStream, DMLAAAJAFLL);
			fileStream.Close();
			if (NNALGKNBCJB.Length > 0)
			{
				Debug.Log(NNALGKNBCJB);
			}
		}
		catch (Exception message)
		{
			Debug.LogError(message);
			fileStream.Close();
		}
	}

	public CBJAFNKEAHL()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
