using System.IO;
using UnityEngine;

namespace UPRProfiler;

public class UPRToolSetting
{
	private bool m_loadScene;

	private bool m_loadAsset;

	private bool m_loadAssetBundle;

	private bool m_instantiate;

	private bool m_enableLuaProfiler;

	private bool m_enableMonoProfiler;

	private string m_projectId = "";

	private string m_customizedServer = "";

	private bool m_enableShaderVariantsCheck;

	private bool m_enableURPOverdraw;

	private bool m_enableFunctionProfiling;

	private static UPRToolSetting instance;

	public static UPRToolSetting Instance => instance;

	public string projectId
	{
		get
		{
			return m_projectId;
		}
		set
		{
			if (m_projectId != value)
			{
				m_projectId = value;
				Save();
			}
		}
	}

	public string customizedServer
	{
		get
		{
			return m_customizedServer;
		}
		set
		{
			if (m_customizedServer != value)
			{
				m_customizedServer = value;
				Save();
			}
		}
	}

	public bool enableLuaProfiler
	{
		get
		{
			return m_enableLuaProfiler;
		}
		set
		{
			if (m_enableLuaProfiler != value)
			{
				m_enableLuaProfiler = value;
				Save();
			}
		}
	}

	public bool enableMonoProfiler
	{
		get
		{
			return m_enableMonoProfiler;
		}
		set
		{
			if (m_enableMonoProfiler != value)
			{
				m_enableMonoProfiler = value;
				Save();
			}
		}
	}

	public bool loadScene
	{
		get
		{
			return m_loadScene;
		}
		set
		{
			if (m_loadScene != value)
			{
				m_loadScene = value;
				Save();
			}
		}
	}

	public bool loadAsset
	{
		get
		{
			return m_loadAsset;
		}
		set
		{
			if (m_loadAsset != value)
			{
				m_loadAsset = value;
				Save();
			}
		}
	}

	public bool loadAssetBundle
	{
		get
		{
			return m_loadAssetBundle;
		}
		set
		{
			if (m_loadAssetBundle != value)
			{
				m_loadAssetBundle = value;
				Save();
			}
		}
	}

	public bool instantiate
	{
		get
		{
			return m_instantiate;
		}
		set
		{
			if (m_instantiate != value)
			{
				m_instantiate = value;
				Save();
			}
		}
	}

	public bool enableShaderVariantsCheck
	{
		get
		{
			return m_enableShaderVariantsCheck;
		}
		set
		{
			if (m_enableShaderVariantsCheck != value)
			{
				m_enableShaderVariantsCheck = value;
				Save();
			}
		}
	}

	public bool enableFunctionProfiling
	{
		get
		{
			return m_enableFunctionProfiling;
		}
		set
		{
			if (m_enableFunctionProfiling != value)
			{
				m_enableFunctionProfiling = value;
				Save();
			}
		}
	}

	public bool enableURPOverdraw
	{
		get
		{
			return m_enableURPOverdraw;
		}
		set
		{
			if (m_enableURPOverdraw != value)
			{
				m_enableURPOverdraw = value;
				Save();
			}
		}
	}

	public static UPRToolSetting MakeInstance()
	{
		instance = Load();
		return instance;
	}

	public static UPRToolSetting Load()
	{
		UPRToolSetting uPRToolSetting = new UPRToolSetting();
		byte[] array = null;
		TextAsset textAsset = Resources.Load<TextAsset>("UPRToolSettings");
		array = ((textAsset != null) ? textAsset.bytes : null);
		if (array != null)
		{
			MemoryStream input = new MemoryStream(array);
			try
			{
				BinaryReader binaryReader = new BinaryReader(input);
				uPRToolSetting.m_enableLuaProfiler = binaryReader.ReadBoolean();
				uPRToolSetting.m_enableMonoProfiler = binaryReader.ReadBoolean();
				uPRToolSetting.m_loadScene = binaryReader.ReadBoolean();
				uPRToolSetting.m_loadAsset = binaryReader.ReadBoolean();
				uPRToolSetting.m_loadAssetBundle = binaryReader.ReadBoolean();
				uPRToolSetting.m_instantiate = binaryReader.ReadBoolean();
				uPRToolSetting.m_projectId = binaryReader.ReadString();
				uPRToolSetting.m_enableShaderVariantsCheck = binaryReader.ReadBoolean();
				uPRToolSetting.m_enableURPOverdraw = binaryReader.ReadBoolean();
				uPRToolSetting.m_customizedServer = binaryReader.ReadString();
				uPRToolSetting.m_enableFunctionProfiling = binaryReader.ReadBoolean();
				binaryReader.Close();
			}
			catch
			{
			}
		}
		else
		{
			uPRToolSetting.Save();
		}
		if (textAsset != null)
		{
			Resources.UnloadAsset(textAsset);
		}
		return uPRToolSetting;
	}

	public void Save()
	{
	}

	public void Reset()
	{
	}
}
