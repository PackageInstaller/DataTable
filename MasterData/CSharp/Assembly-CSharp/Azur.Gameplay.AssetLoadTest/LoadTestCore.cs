using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.AssetLoadTest.LoadEntityTest;
using Azur.Gameplay.Core.Misc;
using Lens.Framework;
using Lens.Framework.Core;

namespace Azur.Gameplay.AssetLoadTest;

public class LoadTestCore : Singleton<LoadTestCore>
{
	private static Dictionary<LoadTestConst.AssetsType, Dictionary<string, AssetsWrapper>> m_AssetsWrappers = new Dictionary<LoadTestConst.AssetsType, Dictionary<string, AssetsWrapper>>();

	private static LoadTestRuntimeControl _mRuntimeControl = new LoadTestRuntimeControl();

	private static bool IsWaitingAllLoadFinish;

	private static Dictionary<string, AssetsWrapper> m_AssetsWrappersDict = new Dictionary<string, AssetsWrapper>();

	public static Action<AssetsWrapper> LoadDoneCallBack;

	public static LoadEntityTestCore LoadEntityTestCore = new LoadEntityTestCore();

	public static LoadTestRuntimeControl Runtime => _mRuntimeControl;

	public static bool Running => _mRuntimeControl.Running;

	public static float TestProgress => _mRuntimeControl.GetProgress();

	public static string TestProgressText => _mRuntimeControl.GetProgressText();

	public override void Initialize(Options options = null)
	{
		m_AssetsWrappers.Clear();
		foreach (object value in Enum.GetValues(typeof(LoadTestConst.AssetsType)))
		{
			m_AssetsWrappers.set_Item((LoadTestConst.AssetsType)value, new Dictionary<string, AssetsWrapper>());
		}
		UpdateSource.AddUpdateEventHandler(Update, "LoadTest");
	}

	public override void Update()
	{
		foreach (Dictionary<string, AssetsWrapper> value in m_AssetsWrappers.Values)
		{
			foreach (AssetsWrapper value2 in value.Values)
			{
				value2.Update();
			}
		}
		foreach (AssetsWrapper value3 in m_AssetsWrappersDict.Values)
		{
			value3.Update();
		}
		_mRuntimeControl.Update();
		if (IsWaitingAllLoadFinish && !_mRuntimeControl.Running)
		{
			IsWaitingAllLoadFinish = false;
			string filePath = RuntimePath.PersistentPath + "/LoadTest/MJRecord_LoadTest_" + DateTime.Now.ToString("yyyy_MMdd_HHmm_ss") + ".csv";
			CsvExporter.ExportToCsv(m_AssetsWrappersDict.Values.ToList(), filePath);
		}
		LoadEntityTestCore.Update();
	}

	public override void LateUpdate()
	{
	}

	public override void Reset()
	{
	}

	public override void Dispose()
	{
		UpdateSource.RemoveUpdateEventHandler(Update);
	}

	public static void StartTestAll()
	{
		_mRuntimeControl.Stop();
		foreach (Dictionary<string, AssetsWrapper> value in m_AssetsWrappers.Values)
		{
			foreach (AssetsWrapper value2 in value.Values)
			{
				_mRuntimeControl.Insert(value2);
			}
		}
		_mRuntimeControl.Start();
	}

	public static void BuildAndTest(string folderPath, long filter, bool recursive = true, bool start = true)
	{
		if (start)
		{
			_mRuntimeControl.Stop();
		}
		foreach (int value in Enum.GetValues(typeof(LoadTestConst.AssetsType)))
		{
			if ((value & filter) != 0L)
			{
				BuildAndTest(folderPath, (LoadTestConst.AssetsType)value, recursive, start: false);
			}
		}
		if (start)
		{
			_mRuntimeControl.Start();
		}
	}

	public static void BuildAndTest(string folderPath, LoadTestConst.AssetsType type, bool recursive = true, bool start = true)
	{
		if (start)
		{
			_mRuntimeControl.Stop();
		}
		BuildAssetsWrapper(folderPath, type, recursive);
		List<string> res = new List<string>();
		LoadTestUtil.FindAssets(ref res, type, folderPath, recursive);
		foreach (string item in res)
		{
			_mRuntimeControl.Insert(m_AssetsWrappers.get_Item(type).get_Item(item));
		}
		if (start)
		{
			_mRuntimeControl.Start();
		}
	}

	public static void StopTest()
	{
		_mRuntimeControl.Stop();
	}

	public static void BuildAssetsWrapper(string folderPath, long filter, bool recursive = true, bool increase = true)
	{
		foreach (int value in Enum.GetValues(typeof(LoadTestConst.AssetsType)))
		{
			if ((value & filter) != 0L)
			{
				BuildAssetsWrapper(folderPath, (LoadTestConst.AssetsType)value, recursive, increase);
			}
		}
	}

	public static void BuildAssetsWrapper(string folderPath, LoadTestConst.AssetsType type, bool recursive = true, bool increase = true)
	{
		List<string> res = new List<string>();
		LoadTestUtil.FindAssets(ref res, type, folderPath, recursive);
		foreach (string item in res)
		{
			Dictionary<string, AssetsWrapper> dictionary = m_AssetsWrappers.get_Item(type);
			if (!dictionary.TryGetValue(item, out var _))
			{
				dictionary.set_Item(item, new AssetsWrapper(item, type));
			}
		}
	}

	public static void ExportToCsv(string path)
	{
		List<AssetsWrapper> list = new List<AssetsWrapper>();
		foreach (Dictionary<string, AssetsWrapper> value in m_AssetsWrappers.Values)
		{
			foreach (AssetsWrapper value2 in value.Values)
			{
				list.Add(value2);
			}
		}
		CsvExporter.ExportToCsv(list, path);
	}

	public static void ClearRecordData()
	{
		foreach (Dictionary<string, AssetsWrapper> value in m_AssetsWrappers.Values)
		{
			foreach (AssetsWrapper value2 in value.Values)
			{
				value2.Recorder.Clear();
			}
		}
		foreach (AssetsWrapper value3 in m_AssetsWrappersDict.Values)
		{
			value3.Recorder.Clear();
		}
	}

	public static void UnLoadAllAssets()
	{
		foreach (Dictionary<string, AssetsWrapper> value in m_AssetsWrappers.Values)
		{
			foreach (AssetsWrapper value2 in value.Values)
			{
				value2.UnLoad();
			}
		}
		foreach (AssetsWrapper value3 in m_AssetsWrappersDict.Values)
		{
			value3.UnLoad();
		}
	}

	public static void DoLoadTestByPreset(string preset)
	{
		_mRuntimeControl.Stop();
		UnLoadAllAssets();
		m_AssetsWrappersDict.Clear();
		AssetsCollector assetsCollector = new AssetsCollector(preset);
		assetsCollector.CollectPath();
		foreach (string assetPath in assetsCollector.GetAssetPathList())
		{
			if (!m_AssetsWrappersDict.TryGetValue(assetPath, out var _))
			{
				m_AssetsWrappersDict.set_Item(assetPath, new AssetsWrapper(assetPath, LoadTestConst.AssetsType.None));
				_mRuntimeControl.Insert(m_AssetsWrappersDict.get_Item(assetPath));
			}
		}
		IsWaitingAllLoadFinish = true;
		_mRuntimeControl.Start();
	}
}
