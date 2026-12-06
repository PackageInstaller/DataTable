using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class BattleEditGridArtDir : HotBehaviour
{
	public Text text;

	private string _subDirPath;

	private OnSelectGridArtDir _cbSelect;

	public string subDirPath
	{
		[CompilerGenerated]
		get
		{
			return _subDirPath;
		}
	}

	public static BattleEditGridArtDir Show(Transform parent, string subDirPath, OnSelectGridArtDir cbSelect)
	{
		BattleEditGridArtDir battleEditGridArtDir = LogicUtils.AddChild<BattleEditGridArtDir>(parent, "UIPrefabsScenes/BattleEditScene/BattleEditGridArtDir", -1, string.Empty);
		battleEditGridArtDir.Init(subDirPath, cbSelect);
		return battleEditGridArtDir;
	}

	private void Init(string subDirPath, OnSelectGridArtDir cbSelect)
	{
		_subDirPath = subDirPath;
		_cbSelect = cbSelect;
		text.text = subDirPath.Replace("grids/", string.Empty).Replace("decoration/", string.Empty);
		GetComponent<Button>().onClick.AddListener(OnClick);
	}

	public void Selected(bool isSelect)
	{
		GetComponent<Image>().color = ((!isSelect) ? Color.white : Color.green);
	}

	public void OnClick()
	{
		_cbSelect(this);
	}
}
