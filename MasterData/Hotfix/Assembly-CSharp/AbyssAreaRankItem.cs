using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class AbyssAreaRankItem : MonoBehaviour
{
	public UITexture texture_bg;

	public UI2DSprite sprite_rank;

	public UILabel label_rank;

	public UILabel label_name;

	public UILabel label_score;

	public UI2DSprite sprite_head;

	public UIGrid grid_team;

	public UI2DSprite[] sprites_teammates;

	public Transform trans_self;

	private string _userCode = string.Empty;

	public void RefreshData(ProtoData_Abyss_groupPlayerInfo playerInfo, int rank)
	{
		if (playerInfo != null)
		{
			_userCode = playerInfo.user_code;
			GLMisc.SetText(label_name, playerInfo.user_name);
			GLMisc.SetText(label_score, playerInfo.abyss_score.ToString());
			RefreshHead(playerInfo.portrait_0);
			RefreshRank(rank);
			RefreshTeam(playerInfo.asbyss_dungeon_charas);
			RefreshSelf(isSelf: false);
		}
	}

	public void RefreshData(ProtoData_Boss_UserRank playerInfo, int rank)
	{
		if (playerInfo != null)
		{
			GLMisc.SetText(label_score, playerInfo.score.ToString());
			RefreshRank(rank);
			ProtoData_Friend__brief userInfo = playerInfo.userInfo;
			if (userInfo != null)
			{
				_userCode = userInfo.user_code;
				GLMisc.SetText(label_name, userInfo.user_name);
				RefreshHead(userInfo.portrait_0);
				RefreshTeam(playerInfo.team);
			}
			RefreshSelf(isSelf: false);
		}
	}

	public void RefreshSelf(bool isSelf)
	{
		GLMisc.SetActive(trans_self, isSelf);
	}

	public void RefreshRank(int rank)
	{
		if (rank <= 3)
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

	public void RefreshHead(int headId)
	{
		GameData_Portrait data = Singleton<DataHub>.Get().GetData<GameData_Portrait>(headId);
		if (data != null)
		{
			GLMisc.SetUI2DSprite(sprite_head, MonoSingleton<UIAtlasMgr>.Get().PortraitPlayer.GetSprite(data.res));
		}
	}

	public void RefreshTeam(int[] team)
	{
		GLMisc.HideAllChild(grid_team.transform);
		if (team != null)
		{
			for (int i = 0; i < team.Length; i++)
			{
				if (i < sprites_teammates.Length)
				{
					GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(team[i]);
					if (data != null)
					{
						GLMisc.SetActive(sprites_teammates[i], in_enable: true);
						GLMisc.SetUI2DSprite(sprites_teammates[i], MonoSingleton<UIAtlasMgr>.Get().CombatPortrait.GetSprite(data.icon));
					}
				}
			}
		}
		grid_team.Reposition();
	}

	public void CB_ClickPlayerHead()
	{
		if (!string.IsNullOrEmpty(_userCode))
		{
			CommonUI.ShowFriendDetail(_userCode);
		}
	}
}
