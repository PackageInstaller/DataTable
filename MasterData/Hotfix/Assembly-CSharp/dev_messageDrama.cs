using System.Collections.Generic;
using System.IO;
using Framework.Data;
using Framework.Helper;
using Framework.Resource;
using GameLogic.GameModules.MessageModule;
using GameLogic.UI;
using UnityEngine;

public class dev_messageDrama : MonoBehaviour
{
	[SerializeField]
	[HideInInspector]
	public string currentDrama;

	private ShortMessageManager _messageManager;

	private Dictionary<string, string> _dictFile = new Dictionary<string, string>();

	public Dictionary<string, string> DictFile => _dictFile;

	public string Filter { get; set; } = string.Empty;

	private void Start()
	{
		Singleton<DataHub>.Get().ReloadAll();
		Localization.LoadCSV(Singleton<AssetsManager>.Get().Load<TextAsset>("String/String").bytes);
		Localization.LoadCSV(Singleton<AssetsManager>.Get().Load<TextAsset>("String/MessageString").bytes, merge: true);
		Localization.language = "zh-CN";
		_messageManager = Singleton<ShortMessageManager>.Get();
		_messageManager.InEditor = true;
		RefreshFileList();
		MonoSingleton<UITransitionMgr>.Get().ShowFadeIn(0.3f, () =>
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_MessageChat });
			_messageManager.StopPlayMessage();
		});
	}

	private void Update()
	{
		GameTimer.Update(Time.deltaTime);
		_messageManager.Update();
	}

	public void LoadDrama()
	{
		Singleton<ShortMessageManager>.Get().LoadMessageDataFile(currentDrama.Replace(".txt", ""));
	}

	public void PlayDrama()
	{
		_messageManager?.StartPlayMessage();
	}

	public void StopDrama()
	{
		_messageManager?.StopPlayMessage();
	}

	public void RefreshFileList()
	{
		_dictFile.Clear();
		RefreshFileInDir(Application.dataPath + "/GameData/Resources/Message", "");
	}

	private void RefreshFileInDir(string path, string directory)
	{
		FileInfo[] files = new DirectoryInfo(path).GetFiles();
		foreach (FileInfo fileInfo in files)
		{
			string fileName = Path.GetFileName(fileInfo.FullName);
			if (!fileName.StartsWith("~$"))
			{
				string path2 = fileInfo.FullName.Replace(".meta", "");
				if (Directory.Exists(path2))
				{
					RefreshFileInDir(path2, directory + fileInfo.Name.Replace(".meta", "/"));
				}
				else if (!(fileInfo.Extension == ".meta"))
				{
					string text = directory + fileName;
					_dictFile.Add(text, text);
				}
			}
		}
	}
}
