using System;
using System.Collections.Generic;
using UnityEngine;

public class RoleTimelinePreload
{
	private static Dictionary<string, List<string>> timelineRecord;

	private List<string> _effectPreloadRecord = new List<string>();

	private List<string> _timelinePreloadRecord = new List<string>();

	private FrameLoader _frameLoader;

	private float _loadJsonTime;

	public FrameLoader Preload()
	{
		try
		{
			_effectPreloadRecord.Clear();
			_timelinePreloadRecord.Clear();
			_frameLoader = MapCtrl.inst.gameObject.AddHotComponent<FrameLoader>();
			if (timelineRecord == null)
			{
				float num = WMUtils.Tick;
				LoadTimelineRecord();
				_loadJsonTime = (float)WMUtils.Tick - num;
			}
			foreach (KeyValuePair<int, BaseUnitModel> dicUnitModel in UnitManager.Inst.DicUnitModels)
			{
				BaseUnitModel value = dicUnitModel.Value;
				string modelName = value.ModelName;
				if (!timelineRecord.ContainsKey(modelName))
				{
					continue;
				}
				List<string> list = timelineRecord.get_Item(modelName);
				for (int i = 0; i < list.Count; i++)
				{
					if (list.get_Item(i).StartsWith("Attack"))
					{
						PreloadOneTimeline(modelName, list.get_Item(i));
					}
				}
				foreach (SkillInfo item in value.ActiveSkill)
				{
					if (item.skBase.needClick)
					{
						PreloadOneTimeline(modelName, item.skBase.skillPerform);
					}
				}
				if (value.CommandSkill != null && value.CommandSkill.skBase.needClick)
				{
					PreloadOneTimeline(modelName, value.CommandSkill.skBase.skillPerform);
				}
				PreloadRoleEff(modelName);
			}
			_frameLoader.Run();
			return _frameLoader;
		}
		catch (Exception ex)
		{
			Debug.LogError("预加载Timeline出错,错误信息:" + ex.ToString());
			return null;
		}
	}

	private void PreloadOneTimeline(string modelName, string timelineName)
	{
		if (timelineName == string.Empty)
		{
			return;
		}
		string text = "Battle/UnitSpine/" + modelName + "/" + timelineName + ".prefab";
		if (_timelinePreloadRecord.Contains(text))
		{
			return;
		}
		_timelinePreloadRecord.Add(text);
		try
		{
			_frameLoader.PrepareLoad(PreloadObj, text);
		}
		catch
		{
			Debug.LogWarning("Timeline预制不存在:" + text);
		}
	}

	private void PreloadRoleEff(string modelName)
	{
		string key = modelName + "_eff";
		if (!timelineRecord.ContainsKey(key))
		{
			return;
		}
		List<string> list = timelineRecord.get_Item(key);
		for (int i = 0; i < list.Count; i++)
		{
			string text = list.get_Item(i).Split(';')[0];
			if (!_effectPreloadRecord.Contains(text))
			{
				_effectPreloadRecord.Add(text);
				string text2 = "Effect/RoleEffects/" + text;
				if (EditorDebug.NeedShowLog())
				{
					Debug.Log("Timeline中配置的特效预加载：" + text2);
				}
				try
				{
					_frameLoader.PrepareLoad(PreloadObj, text2);
				}
				catch
				{
					Debug.LogWarning("Timeline中配置的特效不存在:" + text2);
				}
			}
		}
	}

	private void PreloadObj(string path)
	{
		float num = WMUtils.Tick;
		try
		{
			GameObject obj = UnityEngine.Object.Instantiate(WMResources.Load<GameObject>(path));
			UnityEngine.Object.Destroy(obj);
		}
		catch
		{
		}
		if (AppOptions.inst.showLoadTime)
		{
			Debug.LogError(path + " Timeline 创建耗时：" + ((float)WMUtils.Tick - num) + " ms");
		}
	}

	private void LoadTimelineRecord()
	{
		TextAsset textAsset = WMResources.Load<TextAsset>("Others/RoleTimelineRecord.json.txt", showErrorIfNotExisted: false);
		if (textAsset == null)
		{
			Debug.LogError("角色timeline预加载出错,未找到文件: Others/RoleTimelineRecord.json.txt");
			return;
		}
		object obj = WMJson.Deserialize(textAsset.text);
		timelineRecord = new Dictionary<string, List<string>>();
		Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			List<string> list = new List<string>();
			List<object> list2 = item.Value as List<object>;
			for (int i = 0; i < list2.Count; i++)
			{
				list.Add(list2.get_Item(i).ToString());
			}
			timelineRecord.Add(item.Key, list);
		}
	}
}
