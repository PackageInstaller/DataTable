using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Core;
using Lens.Framework.Extension;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class UIManager : Singleton<UIManager>
{
	public delegate void EventHandler(object sender, BaseEventArgs args);

	private Dictionary<int, List<EventHandler>> m_events = new Dictionary<int, List<EventHandler>>();

	private IBlock[] m_blocks;

	private BattleUI m_rootUI;

	private AssetOperation m_uiManagerInitializeOperation;

	public static bool s_damage_text_show { get; private set; } = true;

	public override void Initialize(Options options = null)
	{
		if (Singleton<UIManager>.p_instance == null)
		{
			return;
		}
		m_uiManagerInitializeOperation = AssetManager.Instance.LoadAssetSync<GameObject>("UI/BigWorld/worldUIRoot.prefab", EAssetOperationModule.UI);
		BattleUI component = Object.Instantiate(m_uiManagerInitializeOperation.GetAsset<GameObject>()).GetComponent<BattleUI>();
		if (!(component != null))
		{
			return;
		}
		m_rootUI = component;
		m_blocks = m_rootUI.GetComponentsInChildren<IBlock>(includeInactive: true);
		if (m_blocks != null)
		{
			IBlock[] blocks = m_blocks;
			for (int i = 0; i < blocks.Length; i++)
			{
				blocks[i].Initialize();
			}
		}
		if (BattleManager.IsInBattle(EntityManager.MainPlayer))
		{
			m_rootUI.ShowBattleUI();
		}
		else
		{
			m_rootUI.ShowOutOfBattleUI();
		}
	}

	public override void EnterGame()
	{
		base.EnterGame();
		if (m_blocks != null)
		{
			IBlock[] blocks = m_blocks;
			for (int i = 0; i < blocks.Length; i++)
			{
				blocks[i].OnStart();
			}
		}
	}

	public static void WorldInitialize()
	{
	}

	public static void BattleStart()
	{
	}

	public static void BattleDispose()
	{
	}

	public override void Update()
	{
		if (m_blocks != null)
		{
			for (int i = 0; i < m_blocks.Length; i++)
			{
				m_blocks[i].OnUpdate();
			}
		}
	}

	public override void MonoUpdate()
	{
		base.MonoUpdate();
		if (m_blocks != null)
		{
			for (int i = 0; i < m_blocks.Length; i++)
			{
				m_blocks[i].MonoUpdate();
			}
		}
	}

	public override void ExitGame()
	{
		if (m_blocks != null)
		{
			for (int i = 0; i < m_blocks.Length; i++)
			{
				Singleton<UIManager>.p_instance.m_blocks[i]?.OnReset();
			}
		}
		base.ExitGame();
	}

	public override void Dispose()
	{
		base.Dispose();
		if (!m_uiManagerInitializeOperation.IsNull() && m_uiManagerInitializeOperation.IsValid)
		{
			m_uiManagerInitializeOperation.Dispose();
		}
	}

	public static IBlock GetBlock<T>() where T : IBlock
	{
		if (Singleton<UIManager>.p_instance == null || Singleton<UIManager>.p_instance.m_blocks == null)
		{
			return null;
		}
		IBlock[] blocks = Singleton<UIManager>.p_instance.m_blocks;
		foreach (IBlock block in blocks)
		{
			if (block.GetType() == typeof(T))
			{
				return block;
			}
		}
		if (Macro.log)
		{
			LogManager.LogError($"Type of {typeof(T)} not found in UIManager.blocks");
		}
		return null;
	}

	public static void DispatchEvent(EEventType type, BaseEventArgs args)
	{
		if (Singleton<UIManager>.p_instance.m_blocks == null)
		{
			return;
		}
		for (int i = 0; i < Singleton<UIManager>.p_instance.m_blocks.Length; i++)
		{
			IBlock block = Singleton<UIManager>.p_instance.m_blocks[i];
			if (block is IEvent)
			{
				((IEvent)block).OnEvent(type, args);
			}
		}
	}

	public static void Transmit(ETransmitType type, ITransmitArgs args)
	{
		if (Singleton<UIManager>.p_instance == null || Singleton<UIManager>.p_instance.m_blocks == null)
		{
			return;
		}
		for (int i = 0; i < Singleton<UIManager>.p_instance.m_blocks.Length; i++)
		{
			IBlock block = Singleton<UIManager>.p_instance.m_blocks[i];
			if (block is ITransmit)
			{
				((ITransmit)block).OnTransmit(type, args);
			}
		}
	}

	public static void GMSetUIShowState(bool showState)
	{
		Singleton<UIManager>.p_instance.m_rootUI.transform.gameObject.SetActive(showState);
		(GetBlock<DamageTextBlock>() as DamageTextBlock).SetRenderState(showState);
		(GetBlock<BattleHeadInfo3DBlock>() as BattleHeadInfo3DBlock).head_root?.gameObject.SetActive(showState);
	}

	public static void SetDamageTextState(bool showState)
	{
		s_damage_text_show = showState;
		(GetBlock<DamageTextBlock>() as DamageTextBlock)?.SetRenderState(showState);
	}

	public static void SetUIRoot(bool showState)
	{
		Singleton<UIManager>.p_instance.m_rootUI.transform.gameObject.SetActive(showState);
	}

	public static void Hide(Transform transform, bool hide)
	{
		Vector3 localPosition = transform.localPosition;
		if (hide && localPosition.y < 10000f)
		{
			localPosition.y += 100000f;
			transform.localPosition = localPosition;
		}
		if (!hide && localPosition.y > 10000f)
		{
			localPosition.y -= 100000f;
			transform.localPosition = localPosition;
		}
	}

	public static Texture2D GetHeroIcon(int index)
	{
		_ = Singleton<UIManager>.p_instance;
		return null;
	}
}
