using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UIComponent_AbyssGroupPlayer : MonoBehaviour
{
	public UILabel label_rank;

	public UILabel label_name;

	public UILabel label_score;

	public UILabel label_PT;

	public UI2DSprite sprite_head;

	public GameObject uiObj_self;

	private ProtoData_Abyss_groupPlayerInfo _abyssPlayer;

	private bool _total;

	public void RefreshData(ProtoData_Abyss_groupPlayerInfo abyssPlayer, int rank, bool total)
	{
		_abyssPlayer = abyssPlayer;
		_total = total;
		if (abyssPlayer != null)
		{
			GLMisc.SetText(label_rank, $"NO.{rank}");
			GLMisc.SetText(label_name, abyssPlayer.user_name);
			GLMisc.SetText(label_score, $"{abyssPlayer.abyss_score}");
			GameData_Portrait data = Singleton<DataHub>.Get().GetData<GameData_Portrait>(abyssPlayer.portrait_0);
			if (data != null)
			{
				GLMisc.SetUI2DSprite(sprite_head, MonoSingleton<UIAtlasMgr>.Get().PortraitPlayer.GetSprite(data.res));
			}
			RefreshSelf(_abyssPlayer.user_code == Singleton<PlayerManager>.Get().Master.Code);
		}
	}

	public void RefreshSelf(bool isSelf)
	{
		if (isSelf)
		{
			GLMisc.SetActive(uiObj_self, in_enable: true);
			GLMisc.SetColor(label_rank, CommonColor.C_FF8560);
			GLMisc.SetColor(label_name, CommonColor.C_FF8560);
			GLMisc.SetColor(label_score, CommonColor.C_FF8560);
			GLMisc.SetColor(label_PT, CommonColor.C_FF8560);
		}
		else
		{
			GLMisc.SetActive(uiObj_self, in_enable: false);
			GLMisc.SetColor(label_rank, CommonColor.C_FFFFFF);
			GLMisc.SetColor(label_name, CommonColor.C_FFFFFF);
			GLMisc.SetColor(label_score, CommonColor.C_FFFFFF);
			GLMisc.SetColor(label_PT, CommonColor.C_FFFFFF);
		}
	}

	public void CB_ClickPlayerHead()
	{
		if (_abyssPlayer != null)
		{
			CommonUI.ShowFriendDetail(_abyssPlayer.user_code);
		}
	}

	public void CB_ClickLookBtn()
	{
		if (_abyssPlayer != null)
		{
			Singleton<AbyssManager>.Get().OpenAbyssBattleArrayPanel(_abyssPlayer.user_id, (!_total) ? _abyssPlayer.rank : 0);
		}
	}
}
