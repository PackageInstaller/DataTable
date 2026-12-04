using IQIGame.Onigao.Framework;
using behaviac;

namespace IQIGame.Onigao.GamePlay;

public class CustomBehaviacLoader : FileManager
{
	private static CustomBehaviacLoader _instance;

	public static void CoverLoader()
	{
		if (_instance == null)
		{
			_instance = new CustomBehaviacLoader();
		}
		_instance.OnEnable();
	}

	private void OnEnable()
	{
	}

	public static void RecoverLoader()
	{
		_instance?.OnDisable();
	}

	public override byte[] FileOpen(string filePath, string ext)
	{
		string fileName = Combine(filePath, ext);
		return Singleton<BehaviacGlobal>.Instance.GetBtContent(fileName);
	}

	public override void FileClose(string filePath, string ext, byte[] fileHandle)
	{
	}

	private string Combine(string filePath, string ext)
	{
		string text = null;
		if (ext == ".bson")
		{
			return filePath + ext + ".bytes";
		}
		return filePath + ext;
	}

	private void OnDisable()
	{
	}
}
