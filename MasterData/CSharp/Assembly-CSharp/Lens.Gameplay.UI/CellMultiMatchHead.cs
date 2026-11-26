using System;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellMultiMatchHead : UIModule
{
	private int m_HeroId;

	private ulong m_PlayerId;

	private string m_HeroHeadUrl;

	private bool m_Online = true;

	private Action m_ClickAction;

	private LImage m_ImgHead;

	private GameObject m_GoWait;

	private LButton m_ClickBtn;

	private Animator m_Animator;

	private Texture2D m_Texture;

	public override void Created()
	{
		InitStaticUI();
		m_ClickBtn.onClick.AddListener(Click);
	}

	public override void Destroy()
	{
		m_ClickBtn.onClick.RemoveListener(Click);
		ClearStaticUI();
		base.Destroy();
	}

	public void SetEmpty()
	{
		m_HeroId = 0;
		m_PlayerId = 0uL;
		SetHeroVisible(visible: false);
		SetReady(isReady: false);
		SetLeaderVisible(visible: false);
	}

	public int GetHeroId()
	{
		return m_HeroId;
	}

	public ulong GetPlayerId()
	{
		return m_PlayerId;
	}

	public void SetHeroState(ulong playerId, int heroId, int clothingId, bool isReady, bool isLeader, bool isOnLine)
	{
		bool flag = playerId != m_PlayerId || heroId != m_HeroId;
		string playerIconUrl = StoreManager.GetStore<MultiTeamStore>().GetPlayerIconUrl(playerId, 4, heroId);
		if (!flag)
		{
			flag = playerIconUrl != m_HeroHeadUrl;
		}
		m_HeroId = heroId;
		m_PlayerId = playerId;
		m_HeroHeadUrl = playerIconUrl;
		SetHeroVisible(visible: true);
		if (flag)
		{
			int num = TDGameExtend.intVal(TDGameTable.GetData("AVATAR_HERO_ID"));
			int num2 = TDGameExtend.intVal(TDGameTable.GetData("AVATAR_HERO_ID_MALE"));
			if (heroId == num || heroId == num2)
			{
				StoreManager.GetStore<MultiTeamStore>().GetPlayerIcon(playerId, 4, SetHeroImg, heroId);
			}
			else
			{
				TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(clothingId);
				if (data != null && data.avatarTexture.Length > 2)
				{
					string icon = data.avatarTexture[2];
					SetHeroImg(icon);
				}
			}
		}
		SetLeaderVisible(isLeader);
		SetPlayerReady(isLeader || (isReady & isOnLine));
		if (isReady)
		{
			SetPlayerWaitVisible(isVisible: false);
		}
	}

	public void SetOnline(bool online)
	{
		m_Online = online;
	}

	public void RefreshOffline(bool ifOnline)
	{
		if (m_Online != ifOnline)
		{
			m_Online = ifOnline;
			if (!ifOnline)
			{
				PlayHeadAnimation("anim_multiteam_state_offine");
			}
			SetOffLineVisible(ifOnline);
		}
	}

	public void RefreshOfflineWithOutAnima(bool ifOnline)
	{
	}

	public void SetVxVisable(bool isVisible)
	{
	}

	private void SetHeroImg(Texture2D texture)
	{
		if (m_Texture != null)
		{
			PhotoManager.ReleaseTexture(m_Texture);
		}
		Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
		if (m_ImgHead != null)
		{
			m_ImgHead.SetSprite(sprite);
			m_Texture = texture;
		}
	}

	public void SetPlayerReady(bool isLeader)
	{
		SetReady(isLeader);
	}

	public void SetPlayerWaitVisible(bool isVisible)
	{
		SetWaitVisible(isVisible);
	}

	public void SetAction(Action action)
	{
		m_ClickAction = action;
	}

	private void InitStaticUI()
	{
		m_ImgHead = bind.GetComponent<LImage>("img_texIconHeroS");
		m_GoWait = bind.GetComponent<RectTransform>("go_wait")?.gameObject;
		m_Animator = bind.GetComponent<Animator>("cell_animator")?.gameObject?.GetComponent<Animator>();
		m_ClickBtn = bind.GetComponent<LButton>("board");
		if (m_ClickBtn == null)
		{
			MJLog.LogError("CellMultiMatchHead: board is null");
		}
		if (m_GoWait == null)
		{
			MJLog.LogError("CellMultiMatchHead: go_wait is null");
		}
		if (m_ImgHead == null)
		{
			MJLog.LogError("CellMultiMatchHead: img_texIconHeroS is null");
		}
	}

	private void ClearStaticUI()
	{
		m_ImgHead = null;
		m_GoWait = null;
	}

	private void SetHeroImg(string icon, bool isAtlas = true)
	{
		if (m_ImgHead != null)
		{
			m_ImgHead.LoadSprite(icon, isAtlas);
		}
	}

	private void SetHeroVisible(bool visible)
	{
		m_ImgHead?.gameObject.SetActive(visible);
		m_Animator?.SetBool("Filled", visible);
	}

	private void SetOffLineVisible(bool visible)
	{
		m_Animator?.SetBool("Offline", !visible);
	}

	private void SetWaitVisible(bool visible)
	{
		m_GoWait?.SetActive(visible);
		m_Animator?.SetBool("Wait", visible);
	}

	private void SetReady(bool isReady)
	{
		m_Animator?.SetBool("Ready", isReady);
	}

	public void PlayHeadAnimation(string animName)
	{
	}

	public void StopHeadAnimation(string animName)
	{
	}

	private void SetLeaderVisible(bool visible)
	{
		m_Animator?.SetBool("Leader", visible);
	}

	private void OnEventStartReady()
	{
		bool ready = true;
		if (m_HeroId > 0)
		{
			SetReady(ready);
		}
	}

	private void OnEventMatchStart()
	{
		bool ready = true;
		if (m_HeroId == 0)
		{
			SetReady(ready);
		}
	}

	private void Click()
	{
		m_ClickAction?.Invoke();
	}
}
