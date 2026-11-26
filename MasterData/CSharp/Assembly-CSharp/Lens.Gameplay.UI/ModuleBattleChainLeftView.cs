using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleBattleChainLeftView : MonoBehaviour
{
	private const string ANIM_SHOW = "anim_battle_chainleft_show";

	private const string ANIM_HIDE = "anim_battle_chainleft_hide";

	private static readonly string[] CHAIN_WORD_PATHS = new string[3] { "UI/Atlas/BattleChain_Page/tex_battle_chain_word_1p.png", "UI/Atlas/BattleChain_Page/tex_battle_chain_word_2p.png", "UI/Atlas/BattleChain_Page/tex_battle_chain_word_3p.png" };

	private static readonly string[] CHAIN_BG_PATHS = new string[3] { "UI/Texture/BattleChain/tex_battle_chain_frame_1p.png", "UI/Texture/BattleChain/tex_battle_chain_frame_2p.png", "UI/Texture/BattleChain/tex_battle_chain_frame_3p.png" };

	[SerializeField]
	private GameObject m_goRoot;

	[SerializeField]
	private Animation m_animation;

	[SerializeField]
	private LImage m_heroHead;

	[SerializeField]
	private LImage m_imgChain;

	[SerializeField]
	private LImage m_imgChain_glow;

	[SerializeField]
	private LImage m_imgBg;

	private int m_playRequestId;

	public float hideDuration
	{
		get
		{
			if (m_animation == null)
			{
				return 0f;
			}
			AnimationState animationState = m_animation.get_Item("anim_battle_chainleft_hide");
			if (!(animationState == null))
			{
				return animationState.length;
			}
			return 0f;
		}
	}

	public void Show(int heroId, int playerId, int teamPos, Texture2D preloadHead = null)
	{
		if (m_goRoot != null)
		{
			m_goRoot.SetActive(value: true);
		}
		SetHeroHead(heroId, playerId, preloadHead);
		SetChainWord(teamPos);
		PlayAnim("anim_battle_chainleft_show");
	}

	public void PlayHide()
	{
		PlayAnim("anim_battle_chainleft_hide");
	}

	public void Hide()
	{
		if (m_animation != null)
		{
			m_animation.Stop();
		}
		if (m_goRoot != null)
		{
			m_goRoot.SetActive(value: false);
		}
	}

	private void PlayAnim(string animName)
	{
		if (m_animation == null)
		{
			MJLog.LogError("[连携] 连携左侧台词缺少 Animation 组件，无法播放 {0}", animName, ELogModule.BattleLogic);
			return;
		}
		m_animation.Stop();
		m_animation.Play(animName);
	}

	private void SetChainWord(int teamPos)
	{
		if (teamPos < 0 || teamPos >= CHAIN_WORD_PATHS.Length)
		{
			teamPos = 0;
		}
		string path = CHAIN_WORD_PATHS[teamPos];
		string path2 = CHAIN_BG_PATHS[teamPos];
		m_imgChain.LoadSprite(path, isAtlas: true, ELImageLoadType.ForceSync);
		m_imgChain_glow.LoadSprite(path, isAtlas: true, ELImageLoadType.ForceSync);
		m_imgBg.LoadSprite(path2, isAtlas: false, ELImageLoadType.ForceSync);
	}

	private void SetHeroHead(int heroId, int playerId, Texture2D preloadHead)
	{
		int num = TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_MALE);
		int num2 = TDGameTable.QueryInt(ConstType.AVATAR_HERO_ID_FEMALE);
		if (heroId == num || heroId == num2)
		{
			AzurWorld.MultipleDungeonMgr.CurBattleAdapter.GetTeamDataInPlayerId(playerId);
			m_heroHead.enabled = false;
			m_heroHead.LoadSprite(string.Empty);
			int requestId = ++m_playRequestId;
			if (preloadHead != null)
			{
				m_heroHead.enabled = true;
				Rect rect = new Rect(0f, 0f, preloadHead.width, preloadHead.height);
				m_heroHead.sprite = Sprite.Create(preloadHead, rect, Vector2.one * 0.5f);
				return;
			}
			StoreManager.GetStore<MultiTeamStore>().GetPlayerIcon((ulong)playerId, 5, (Texture2D texture) =>
			{
				if (!(texture == null) && !(this == null) && requestId == m_playRequestId)
				{
					m_heroHead.enabled = true;
					m_heroHead.LoadSprite(string.Empty);
					Rect rect2 = new Rect(0f, 0f, texture.width, texture.height);
					Vector2 pivot = Vector2.one * 0.5f;
					Sprite sprite = Sprite.Create(texture, rect2, pivot);
					m_heroHead.sprite = sprite;
				}
			}, heroId);
		}
		else
		{
			m_playRequestId++;
			m_heroHead.enabled = true;
			MultTeamNumData teamDataInPlayerId = AzurWorld.MultipleDungeonMgr.CurBattleAdapter.GetTeamDataInPlayerId(playerId);
			if (teamDataInPlayerId != null && teamDataInPlayerId.TryGetHeroById(heroId, out var data) && data.ClothingId > 0)
			{
				LoadHeroHeadByClothingId(data.ClothingId);
			}
			else
			{
				LoadHeroHeadByClothingId(heroId);
			}
		}
	}

	private void LoadHeroHeadByClothingId(int clothingId)
	{
		TDHeroClothing data = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(clothingId);
		if (!(data == null) && data.avatarTexture.Length > 1)
		{
			m_heroHead.LoadSprite(data.avatarTexture[0], isAtlas: false, ELImageLoadType.ForceSync);
		}
	}
}
