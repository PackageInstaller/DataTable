using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleMultiHeroHead : UIModule
{
	private LImage m_HeroHead;

	private LImage m_KiboHead;

	private GameObject m_GoHero;

	private int m_PlayerId;

	private int m_lastPlayerId;

	private Texture2D m_Texture;

	public int HeroId { get; private set; }

	public int ClothingId { get; private set; }

	public string HeroHeadUrl { get; private set; }

	public int KiboId { get; private set; }

	public override void Created()
	{
		InitStaticUI();
	}

	public override void Destroy()
	{
		ClearStaticUI();
		base.Destroy();
	}

	public void Init(int heroId, int kiboId, int playerId, int clothingId)
	{
		m_lastPlayerId = playerId;
		m_PlayerId = playerId;
		ClothingId = clothingId;
		SetHeroHeadActive(active: true);
		ChangeHeroId(heroId);
		ChangeKiboId(kiboId);
		m_KiboHead?.gameObject.SetActive(value: false);
	}

	public void SetEmpty()
	{
		SetHeroHeadActive(active: false);
		m_KiboHead?.gameObject.SetActive(value: true);
	}

	public void ChangeHeroId(int newHeroId)
	{
		bool flag = m_lastPlayerId != m_PlayerId || newHeroId != HeroId;
		string playerIconUrl = StoreManager.GetStore<MultiTeamStore>().GetPlayerIconUrl((ulong)m_PlayerId, 4, HeroId);
		if (!flag)
		{
			flag = playerIconUrl != HeroHeadUrl;
		}
		if (newHeroId <= 0)
		{
			MJLog.LogError("多人组队, Hero id is invalid");
		}
		else
		{
			if (newHeroId == HeroId && playerIconUrl == HeroHeadUrl)
			{
				return;
			}
			HeroId = newHeroId;
			HeroHeadUrl = playerIconUrl;
			if (!flag)
			{
				return;
			}
			int num = TDGameExtend.intVal(TDGameTable.GetData("AVATAR_HERO_ID"));
			int num2 = TDGameExtend.intVal(TDGameTable.GetData("AVATAR_HERO_ID_MALE"));
			if (newHeroId == num || newHeroId == num2)
			{
				StoreManager.GetStore<MultiTeamStore>().GetPlayerIcon((ulong)m_PlayerId, 4, SetHeroImg, HeroId);
				return;
			}
			TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(ClothingId);
			if (2 < data.avatarTexture.Length)
			{
				string head = data.avatarTexture[2];
				SetHeroHead(head);
			}
		}
	}

	public void ChangeKiboId(int newKiboId)
	{
		if (newKiboId > 0)
		{
			KiboId = newKiboId;
			string empty = string.Empty;
			SetKiboHead(empty);
		}
	}

	private void InitStaticUI()
	{
		m_HeroHead = bind.GetComponent<LImage>("head");
		m_KiboHead = bind.GetComponent<LImage>("kibo_head");
		m_GoHero = bind.GetComponent<RectTransform>("go_hero")?.gameObject;
		if (m_HeroHead == null)
		{
			MJLog.LogError("Hero head Get LImage failed, gameobject name: {0}", gameObject.name);
		}
		if (m_KiboHead == null)
		{
			MJLog.LogError("Kibo head Get LImage failed, gameobject name: {0}", gameObject.name);
		}
		if (m_GoHero == null)
		{
			MJLog.LogError("go_hero Get RectTransform failed, gameobject name: {0}", gameObject.name);
		}
	}

	private void ClearStaticUI()
	{
		m_HeroHead = null;
		m_KiboHead = null;
		m_GoHero = null;
	}

	private void SetHeroImg(Texture2D texture)
	{
		if (m_Texture != null)
		{
			PhotoManager.ReleaseTexture(m_Texture);
		}
		Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f));
		m_HeroHead.SetSprite(sprite);
		m_Texture = texture;
	}

	private void SetHeroHead(string head, bool isDynamic = true)
	{
		if (string.IsNullOrEmpty(head))
		{
			MJLog.LogError("多人组队，传入参数Hero head为空，ModuleMultiHeroHead");
		}
		else
		{
			m_HeroHead?.LoadSprite(head, isDynamic);
		}
	}

	private void SetKiboHead(string head)
	{
		if (!string.IsNullOrEmpty(head))
		{
			m_KiboHead?.LoadSprite(head);
		}
	}

	private void SetHeroHeadActive(bool active)
	{
		m_GoHero?.SetActive(active);
	}
}
