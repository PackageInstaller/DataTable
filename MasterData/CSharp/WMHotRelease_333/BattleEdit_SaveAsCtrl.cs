using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class BattleEdit_SaveAsCtrl : HotBehaviour
{
	public InputField inputId;

	public void OnClickSaveAs()
	{
		string id = inputId.text;
		if (id == string.Empty)
		{
			AlertManager.ShowMini("请输入编号Id!");
			return;
		}
		string text = string.Empty;
		string text2 = Directory.GetParent(Application.dataPath).FullName + "/Assets/ResourcesHot/Scenes/BattleMapData/MapConfig/";
		if (BattleEditScene.inst.editType == BattleEditScene.EditType.Art)
		{
			text = MapGridData.GetArtConfigPath(id);
		}
		else if (BattleEditScene.inst.editType == BattleEditScene.EditType.Logic)
		{
			text = MapGridData.GetLogicConfigPath(id);
		}
		string text3 = Path.Combine(Application.dataPath, "./ResourcesHot/" + text);
		if (File.Exists(text3))
		{
			AlertManager.ShowModal("此编号文件:" + text3 + " 已经存在,是否需要覆盖?", () =>
			{
				BattleEditScene.inst.SaveAs(id);
				Hide();
			}, null, string.Empty, string.Empty);
		}
		else
		{
			BattleEditScene.inst.SaveAs(id);
			Hide();
		}
	}

	public void OnClickCancel()
	{
		gameObject.SetActive(value: false);
	}

	public void Show()
	{
		gameObject.SetActive(value: true);
	}

	public void Hide()
	{
		gameObject.SetActive(value: false);
	}
}
