using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UINode_MainRank : MonoBehaviour
{
	public UILabel uiLabel_name;

	public UI2DSprite uiSprite_portrait;

	public UI2DSprite uiSprite_box;

	public UI2DSprite uiSprite_boxDefault;

	private string _userCode;

	public void RefreshData(string userCode, string name, int portraitId, int boxId)
	{
		_userCode = userCode;
		GameData_Portrait data = Singleton<DataHub>.Get().GetData<GameData_Portrait>(portraitId);
		if (data != null)
		{
			GLMisc.SetUI2DSprite(uiSprite_portrait, MonoSingleton<UIAtlasMgr>.Get().PortraitPlayer.GetSprite(data.res));
		}
		else
		{
			GLMisc.SetUI2DSprite(uiSprite_portrait, null);
		}
		GameData_Portrait data2 = Singleton<DataHub>.Get().GetData<GameData_Portrait>(boxId);
		if (data2 != null)
		{
			GLMisc.SetUI2DSprite(uiSprite_box, MonoSingleton<UIAtlasMgr>.Get().PortraitPlayer.GetSprite(data2.res));
		}
		else
		{
			GLMisc.SetUI2DSprite(uiSprite_box, null);
		}
		if (uiSprite_box.sprite2D == null)
		{
			GLMisc.SetActive(uiSprite_boxDefault, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(uiSprite_boxDefault, in_enable: false);
		}
		uiLabel_name.text = name;
	}

	public void CB_CheckDetail()
	{
		if (!string.IsNullOrEmpty(_userCode))
		{
			CommonUI.ShowFriendDetail(_userCode);
		}
	}
}
