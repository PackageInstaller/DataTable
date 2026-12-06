using System.Collections.Generic;
using System.IO;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class BattleEditGridArtSelectorV2 : HotBehaviour
{
	public GridLayoutGroup grid;

	public GridLayoutGroup gridDir;

	public ScrollGridAutoSetup autoSetup;

	public ScrollGridAutoSetup autoSetupDir;

	public GridLayoutGroup gridYDir;

	private List<string> _xDirNames = new List<string>();

	private List<string> _yDirNames = new List<string>();

	private BattleEditGridArtType _type;

	private Dictionary<string, Dictionary<string, BattleEditGridArtData>> _dicDatas = new Dictionary<string, Dictionary<string, BattleEditGridArtData>>();

	private BattleEditGridArtDir _lastXSelectDir;

	private BattleEditGridArtDir _lastYSelectDir;

	private void OnEnable()
	{
		HideOtherMeshs(isHide: true);
	}

	private void OnDisable()
	{
		HideOtherMeshs(isHide: false);
	}

	private void HideOtherMeshs(bool isHide)
	{
		if (!(MapGridLayout.inst == null))
		{
			TextMesh[] componentsInChildren = MapGridLayout.inst.gameObject.GetComponentsInChildren<TextMesh>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].color = new Color(componentsInChildren[i].color.r, componentsInChildren[i].color.g, componentsInChildren[i].color.b, (!isHide) ? 1f : 0f);
			}
			List<BattleEditMapPointUnit> lstMonsterPoints = BattleEditMapGridLayoutExt.inst.lstMonsterPoints;
			for (int j = 0; j < lstMonsterPoints.Count; j++)
			{
				lstMonsterPoints.get_Item(j).gameObject.SetActive(!isHide);
			}
		}
	}

	public void SetRenderQueue()
	{
		BattleEditGridArtItem[] hotComponentsInChildren = gameObject.GetHotComponentsInChildren<BattleEditGridArtItem>();
		for (int i = 0; i < hotComponentsInChildren.Length; i++)
		{
			GameObject itemGo = hotComponentsInChildren[i].itemGo;
			if (itemGo == null)
			{
				continue;
			}
			SkeletonMecanim[] componentsInChildren = itemGo.GetComponentsInChildren<SkeletonMecanim>();
			MeshRenderer[] componentsInChildren2 = itemGo.GetComponentsInChildren<MeshRenderer>();
			for (int j = 0; j < componentsInChildren.Length; j++)
			{
				componentsInChildren[j].enabled = false;
			}
			for (int k = 0; k < componentsInChildren2.Length; k++)
			{
				Material[] materials = componentsInChildren2[k].materials;
				for (int l = 0; l < materials.Length; l++)
				{
					materials[l].renderQueue = 3005;
				}
			}
		}
	}

	public static BattleEditGridArtSelectorV2 Show(Transform parent, BattleEditGridArtType type, Dictionary<string, BattleEditGridArtData> datas, string curId, bool needDir, OnSelectGridArtItem cbSelect)
	{
		BattleEditGridArtSelectorV2 ctrl = LogicUtils.AddChild<BattleEditGridArtSelectorV2>(parent, "UIPrefabsScenes/BattleEditScene/BattleEditGridArtSelectorV2", -1, string.Empty);
		ctrl.Init(type, datas, curId, needDir, (BattleEditGridArtData data) =>
		{
			ctrl.DestroySelf();
			cbSelect(data);
		});
		return ctrl;
	}

	private void ClearDir()
	{
		_xDirNames.Clear();
		_yDirNames.Clear();
		_dicDatas.Clear();
	}

	private void Init(BattleEditGridArtType type, Dictionary<string, BattleEditGridArtData> datas, string curId, bool needDir, OnSelectGridArtItem cbSelect)
	{
		_type = type;
		grid.transform.localPosition += new Vector3(0f, 0f, -30f);
		ClearDir();
		string text = null;
		string text2 = null;
		_yDirNames.Add("Common");
		foreach (KeyValuePair<string, BattleEditGridArtData> data in datas)
		{
			string subPath = data.Value.subPath;
			string text3 = (needDir ? Path.GetDirectoryName(subPath).Replace("\\", "/") : "NO_DIR");
			if (!_dicDatas.ContainsKey(text3))
			{
				_dicDatas.set_Item(text3, new Dictionary<string, BattleEditGridArtData>());
			}
			_dicDatas.get_Item(text3).set_Item(data.Key, data.Value);
			string[] array = text3.Split('/');
			if (!_xDirNames.Contains(array[0]))
			{
				_xDirNames.Add(array[0]);
			}
			if (!_yDirNames.Contains(array[1]))
			{
				_yDirNames.Add(array[1]);
			}
			if (text2 == null)
			{
				text2 = text3;
			}
			if (text == null && data.Value.id == curId)
			{
				text = text3;
			}
		}
		if (text2 == null)
		{
			Debug.LogError("没有任何可选项！");
			return;
		}
		string text4 = _xDirNames.get_Item(0);
		string text5 = Cookie.GetPublic("LastXSelectDir_" + _type, string.Empty);
		if (text5 != string.Empty)
		{
			text4 = text5;
		}
		string text6 = _yDirNames.get_Item(0);
		string text7 = Cookie.GetPublic("LastYSelectDir_" + _type, string.Empty);
		if (text7 != string.Empty)
		{
			text6 = text7;
		}
		if (text == null || !_dicDatas.ContainsKey(text))
		{
			text = text2;
		}
		for (int i = 0; i < _xDirNames.Count; i++)
		{
			BattleEditGridArtDir battleEditGridArtDir = CreateXDirChild(_xDirNames.get_Item(i), curId, cbSelect);
			autoSetupDir.RefreshGrid();
			if (text4 == _xDirNames.get_Item(i))
			{
				battleEditGridArtDir.Selected(isSelect: true);
				_lastXSelectDir = battleEditGridArtDir;
			}
		}
		for (int j = 0; j < _yDirNames.Count; j++)
		{
			BattleEditGridArtDir battleEditGridArtDir2 = CreateYDirChild(_yDirNames.get_Item(j), curId, cbSelect);
			if (text6 == _yDirNames.get_Item(j))
			{
				battleEditGridArtDir2.Selected(isSelect: true);
				_lastYSelectDir = battleEditGridArtDir2;
			}
		}
		RefreshItems(curId, cbSelect);
	}

	private BattleEditGridArtDir CreateXDirChild(string subDirPath, string curId, OnSelectGridArtItem cbSelect)
	{
		return BattleEditGridArtDir.Show(gridDir.transform, subDirPath, (BattleEditGridArtDir dirCtrl) =>
		{
			if (_lastXSelectDir != null)
			{
				_lastXSelectDir.Selected(isSelect: false);
				_lastXSelectDir = dirCtrl;
			}
			dirCtrl.Selected(isSelect: true);
			Cookie.SetPublic("LastXSelectDir_" + _type, subDirPath);
			RefreshItems(curId, cbSelect);
		});
	}

	private BattleEditGridArtDir CreateYDirChild(string subDirPath, string curId, OnSelectGridArtItem cbSelect)
	{
		return BattleEditGridArtDir.Show(gridYDir.transform, subDirPath, (BattleEditGridArtDir dirCtrl) =>
		{
			if (_lastYSelectDir != null)
			{
				_lastYSelectDir.Selected(isSelect: false);
				_lastYSelectDir = dirCtrl;
			}
			dirCtrl.Selected(isSelect: true);
			Cookie.SetPublic("LastYSelectDir_" + _type, subDirPath);
			RefreshItems(curId, cbSelect);
		});
	}

	private void RefreshItems(string curId, OnSelectGridArtItem cbSelect)
	{
		LogicUtils.ClearAllOldContents(grid.transform, true);
		string key = _lastXSelectDir.subDirPath + "/" + _lastYSelectDir.subDirPath;
		if (!_dicDatas.ContainsKey(key))
		{
			return;
		}
		foreach (KeyValuePair<string, BattleEditGridArtData> item in _dicDatas.get_Item(key))
		{
			BattleEditGridArtItem battleEditGridArtItem = BattleEditGridArtItem.Show(_type, grid.transform, item.Value, cbSelect);
			if (item.Value.id == curId)
			{
				battleEditGridArtItem.Selected();
			}
		}
		autoSetup.RefreshGrid();
		SetRenderQueue();
	}

	public void OnClickMask()
	{
		DestroySelf();
	}

	public void DestroySelf()
	{
		Object.Destroy(gameObject);
	}
}
