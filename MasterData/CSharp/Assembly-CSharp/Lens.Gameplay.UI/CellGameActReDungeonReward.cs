using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class CellGameActReDungeonReward : UIModule
{
	private const string IMG_FINISH_STAR = "img_finishStar";

	private const string ACTIVE_FX_NORMAL = "active_FxNormal";

	private const string ACTIVE_FX_GLOD = "active_FxGlod";

	private const string ACTIVE_SELF = "active_self";

	private const string ACTIVE_EXTRA = "active_extra";

	private const string ACTIVE_FINISH_STAR = "active_finish_star";

	private LImageBinderWrap<string> m_imgFinishStar;

	private GameObjectBinderWrapBool m_activeFxNormal;

	private GameObjectBinderWrapBool m_activeFxGlod;

	private GameObjectBinderWrapBool m_activeSelf;

	private GameObjectBinderWrapBool m_activeExtra;

	private GameObjectBinderWrapBool m_activeFinishStar;

	private const string ANIM_INIT_ANIM = "anim_initAnim";

	private const string MODULE_CELL_ICON_BAG = "module_cellIconBag";

	private const string PARTICLE_SYSTEM = "particleSystem";

	private Animation m_animInitAnim;

	private RectTransform m_moduleCellIconBag;

	private ParticleSystem m_particleSystem;

	private CellIconBag m_cellIconBag;

	private uint _itemId;

	private uint _itemType;

	public bool activeExtra
	{
		get
		{
			return m_activeExtra.Value;
		}
		set
		{
			m_activeExtra.Value = value;
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_animInitAnim = bind.GetComponent<Animation>("anim_initAnim");
		m_moduleCellIconBag = bind.GetComponent<RectTransform>("module_cellIconBag");
		m_particleSystem = bind.GetComponent<ParticleSystem>("particleSystem");
		m_imgFinishStar = new LImageBinderWrap<string>("img_finishStar", bind);
		m_activeFxNormal = new GameObjectBinderWrapBool("active_FxNormal", bind);
		m_activeFxGlod = new GameObjectBinderWrapBool("active_FxGlod", bind);
		m_activeSelf = new GameObjectBinderWrapBool("active_self", bind);
		m_activeExtra = new GameObjectBinderWrapBool("active_extra", bind);
		m_activeFinishStar = new GameObjectBinderWrapBool("active_finish_star", bind);
	}

	public override void Created()
	{
		m_cellIconBag = AddModule<CellIconBag, GameObject>(this, m_moduleCellIconBag.gameObject);
	}

	public void SetShow(bool active)
	{
		m_activeSelf.Value = active;
	}

	public override void OnPreOpen()
	{
	}

	public void Refresh(uint itemId, uint itemType, string itemNumTxt, bool isFinish, bool playFx = true, string animKey = null, bool notShowAccess = false)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("itemNumTxt", itemNumTxt);
		if (notShowAccess)
		{
			luaTable.Set("notShowAccess", value: true);
		}
		m_cellIconBag.scriptObject.DoAction("setGeneralContent", itemType, itemId, luaTable);
		_itemId = itemId;
		_itemType = itemType;
		if (m_particleSystem != null)
		{
			int num = LuaShitManager.L_ItemTplManager.DoFunc<int, int, LuaTable>("getItemConfig", (int)itemType, (int)itemId).Get<int>("quality");
			if (num < 4)
			{
				if (ColorUtility.TryParseHtmlString(GetFXColor(num), out var color))
				{
					m_activeFxNormal.Value = true;
					m_activeFxGlod.Value = false;
					ParticleSystem.MainModule main = m_particleSystem.main;
					ParticleSystem.MinMaxGradient startColor = new ParticleSystem.MinMaxGradient(color);
					main.startColor = startColor;
				}
			}
			else if (num == 4)
			{
				m_activeFxNormal.Value = false;
				m_activeFxGlod.Value = true;
			}
		}
		m_activeFinishStar.Value = isFinish;
	}

	public string GetFXColor(int quality)
	{
		return quality switch
		{
			0 => "#636363", 
			1 => "#53b685", 
			2 => "#6795ff", 
			3 => "#7158f5", 
			_ => "#636363", 
		};
	}

	public void PlayFXAnim(string animeKey = null)
	{
		if (animeKey == null)
		{
			animeKey = "anim_dungeon_reward_get";
		}
		m_animInitAnim.Stop();
		m_animInitAnim.Rewind();
		m_animInitAnim.Play(animeKey);
		m_activeSelf.Value = true;
	}
}
