using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class AbyssRankItem : MonoBehaviour
{
	public UI2DSprite sprite_rank;

	public UILabel label_rank;

	public UI2DSprite sprite_head;

	public UI2DSprite sprite_box;

	public UILabel label_name;

	public UILabel label_score;

	public UITexture texture_bg;

	public Transform trans_self;

	public GameObject obj_lookBtn;

	private ProtoData_Abyss_groupPlayerInfo _playerInfo;

	private bool _total;

	public void RefreshData(ProtoData_Abyss_groupPlayerInfo playerInfo, int rank, bool total)
	{
		_playerInfo = playerInfo;
		_total = total;
		if (playerInfo != null)
		{
			GLMisc.SetText(label_name, playerInfo.user_name);
			GLMisc.SetText(label_score, playerInfo.abyss_score.ToString());
			RefreshHead(playerInfo.portrait_0);
			RefreshRank(rank);
			RefreshSelfPos(isMine: false);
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
	}

	public void RefreshSelfPos(bool isMine)
	{
		GLMisc.SetActive(trans_self, isMine);
	}

	public void RefreshRank(int rank)
	{
		if (rank <= 3 && rank > 0)
		{
			GLMisc.SetActive(sprite_rank, in_enable: true);
			GLMisc.SetActive(label_rank, in_enable: false);
			GLMisc.SetUI2DSprite(sprite_rank, MonoSingleton<UIAtlasMgr>.Get().Abyss.GetSprite(rank.ToString()));
			GLMisc.SetUITexture(texture_bg, GLMisc.LoadUITexture($"Rank{rank}", "Abyss"));
		}
		else
		{
			GLMisc.SetActive(sprite_rank, in_enable: false);
			GLMisc.SetActive(label_rank, in_enable: true);
			GLMisc.SetText(label_rank, rank.ToString());
			GLMisc.SetUITexture(texture_bg, GLMisc.LoadUITexture("Rank0", "Abyss"));
		}
	}

	public void RefreshSelfRank(bool isInTop, int rank)
	{
		if (!isInTop)
		{
			if (rank == -1)
			{
				GLMisc.SetText(label_rank, "--");
			}
			else
			{
				GLMisc.SetText(label_rank, rank + "%");
			}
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
