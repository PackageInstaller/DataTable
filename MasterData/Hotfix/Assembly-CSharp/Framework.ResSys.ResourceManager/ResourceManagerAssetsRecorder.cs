using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Framework.ResSys.ResourceManager;

public class ResourceManagerAssetsRecorder : MonoBehaviour
{
	private HashSet<string> BJOHMCLNHMI = new HashSet<string>();

	private bool CCKKNCHIGDO;

	private static ResourceManagerAssetsRecorder HEHLDLFJBBH;

	private string DKLBJDDIGPE;

	public static ResourceManagerAssetsRecorder IMEHFOJFKKB => HEHLDLFJBBH;

	private void MMNAPBFKPHK()
	{
		FileStream fileStream = File.OpenWrite(DKLBJDDIGPE);
		StreamWriter streamWriter = new StreamWriter(fileStream);
		foreach (string item in BJOHMCLNHMI)
		{
			streamWriter.WriteLine(item);
		}
		streamWriter.Close();
		fileStream.Close();
	}

	private void Awake()
	{
		DKLBJDDIGPE = Path.Combine(FFHMEDHDOCG.AFCJHBHEIOE(), "ResourceManagerAssetsRecorder.txt");
		CCKKNCHIGDO = File.Exists(DKLBJDDIGPE);
	}

	public void PNKJALJDFIM(string LJOKKHADJFE)
	{
		if (CCKKNCHIGDO)
		{
			BJOHMCLNHMI.Add(LJOKKHADJFE);
		}
	}

	private void OnGUI()
	{
		if (CCKKNCHIGDO && GUI.Button(new Rect((float)Screen.width / 2f - 150f, 0f, 300f, 50f), "SaveToFile"))
		{
			MMNAPBFKPHK();
		}
	}
}
