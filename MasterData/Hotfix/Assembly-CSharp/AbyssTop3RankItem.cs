using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class AbyssTop3RankItem : MonoBehaviour
{
	public GameObject uiObj_pt;

	public UI2DSprite sprite_head;

	public UI2DSprite sprite_box;

	public UI2DSprite sprite_boxDefault;

	public UILabel label_name;

	public UILabel label_score;

	public GameObject obj_lookBtn;

	public GameObject uiObj_portrait;

	private ProtoData_Abyss_groupPlayerInfo _playerInfo;

	private bool _total;

	public void RefreshData(ProtoData_Abyss_groupPlayerInfo playerInfo, bool total)
	{
		_playerInfo = playerInfo;
		_total = total;
		if (playerInfo != null)
		{
			GLMisc.SetActive(uiObj_portrait, in_enable: true);
			GLMisc.SetActive(uiObj_pt, in_enable: true);
			GLMisc.SetText(label_name, playerInfo.user_name);
			GLMisc.SetText(label_score, playerInfo.abyss_score.ToString());
			RefreshHead(playerInfo.portrait_0);
			RefreshBox(playerInfo.portrait_1, isShow: true);
			SetLookBtnActive(playerInfo.user_id != Singleton<PlayerManager>.Get().Master.UserID);
		}
		else
		{
			GLMisc.SetActive(uiObj_portrait, in_enable: false);
			GLMisc.SetActive(uiObj_pt, in_enable: false);
			GLMisc.SetText(label_name, string.Empty);
			GLMisc.SetText(label_score, string.Empty);
			RefreshHead(0);
			RefreshBox(0, isShow: false);
			SetLookBtnActive(isActive: false);
		}
	}

	public void SetLookBtnActive(bool isActive)
	{
		GLMisc.SetActive(obj_lookBtn, isActive);
	}

	public void RefreshHead(int headId)
	{
		GameData_Portrait data = Singleton<DataHub>.Get().GetData<GameData_Portrait>(headId);
		if (data != null)
		{
			GLMisc.SetUI2DSprite(sprite_head, MonoSingleton<UIAtlasMgr>.Get().PortraitPlayer.GetSprite(data.res));
		}
		else
		{
			GLMisc.SetUI2DSprite(sprite_head, null);
		}
	}

	public void RefreshBox(int boxId, bool isShow)
	{
		GameData_Portrait data = Singleton<DataHub>.Get().GetData<GameData_Portrait>(boxId);
		if (data != null)
		{
			GLMisc.SetUI2DSprite(sprite_box, MonoSingleton<UIAtlasMgr>.Get().PortraitPlayer.GetSprite(data.res));
		}
		else
		{
			GLMisc.SetUI2DSprite(sprite_box, null);
		}
		if ((sprite_box.sprite2D == null) & isShow)
		{
			GLMisc.SetActive(sprite_boxDefault.gameObject, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(sprite_boxDefault.gameObject, in_enable: false);
		}
	}

	public void CB_ClickPlayerHead()
	{
		if (_playerInfo != null)
		{
			CommonUI.ShowFriendDetail(_playerInfo.user_code);
		}
	}

	public void CB_ClickLookBtn()
	{
		if (_playerInfo != null)
		{
			Singleton<AbyssManager>.Get().OpenAbyssBattleArrayPanel(_playerInfo.user_id, (!_total) ? _playerInfo.rank : 0);
		}
	}
}
