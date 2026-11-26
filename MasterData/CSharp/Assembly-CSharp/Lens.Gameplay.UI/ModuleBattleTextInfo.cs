using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Item;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleBattleTextInfo : UIModule, IUpdateSystem
{
	private class ActiveEntry
	{
		public RectTransform go;

		public float leftTime;

		public BattleInfoDamageText damageModule;

		public BattleInfoEventText eventModule;

		public float damage;

		public int layer;

		public Vector2 animFrom;

		public Vector2 animTo;

		public float animTime;

		public bool isDismissing;

		public bool IsAnimating
		{
			get
			{
				if (animTime >= 0f)
				{
					return animTime < 0.33f;
				}
				return false;
			}
		}
	}

	private const string LAYOUT = "layout";

	private const string POOL = "pool";

	private const string EVENT_TEXT1 = "eventText1";

	private const string EVENT_TEXT2 = "eventText2";

	private const string EVENT_TEXT3 = "eventText3";

	private const string EVENT_TEXT4 = "eventText4";

	private const string DAMAGE_TEXT1 = "damageText1";

	private const string DAMAGE_TEXT2 = "damageText2";

	private const string DAMAGE_TEXT3 = "damageText3";

	private const string DAMAGE_TEXT4 = "damageText4";

	private const string DAMAGE_TEXT5 = "damageText5";

	private const string DAMAGE_TEXT6 = "damageText6";

	private const string DAMAGE_TEXT7 = "damageText7";

	private const string DAMAGE_TEXT8 = "damageText8";

	private const string DAMAGE_TEXT9 = "damageText9";

	private RectTransform m_layout;

	private RectTransform m_pool;

	private RectTransform m_eventText1;

	private RectTransform m_eventText2;

	private RectTransform m_eventText3;

	private RectTransform m_eventText4;

	private RectTransform m_damageText1;

	private RectTransform m_damageText2;

	private RectTransform m_damageText3;

	private RectTransform m_damageText4;

	private RectTransform m_damageText5;

	private RectTransform m_damageText6;

	private RectTransform m_damageText7;

	private RectTransform m_damageText8;

	private RectTransform m_damageText9;

	private static readonly Vector2[] SLOT_POSITIONS = new Vector2[3]
	{
		new Vector2(-634f, -190f),
		new Vector2(-568f, -95f),
		new Vector2(-502f, 0f)
	};

	private static readonly Vector2[] MOBILE_SLOT_POSITIONS = new Vector2[3]
	{
		new Vector2(-634f, 30f),
		new Vector2(-568f, 125f),
		new Vector2(-502f, 220f)
	};

	private const float INITIAL_SHOW_TIME = 3f;

	private const float DAMAGE_UPDATE_TIME = 1f;

	private const float MOVE_ANIM_DURATION = 0.33f;

	private RectTransform[] m_damageTexts;

	private BattleInfoDamageText[] m_damageModules;

	private RectTransform[] m_eventTemplates;

	private readonly Queue<(RectTransform go, BattleInfoEventText module)>[] m_eventPool = new Queue<(RectTransform, BattleInfoEventText)>[4];

	private static readonly Dictionary<int, BattleInfoEventText.BattleTextInfoType> SKILL_TAG_LIST = new Dictionary<int, BattleInfoEventText.BattleTextInfoType>
	{
		{
			17,
			BattleInfoEventText.BattleTextInfoType.Pet
		},
		{
			18,
			BattleInfoEventText.BattleTextInfoType.Block
		},
		{
			19,
			BattleInfoEventText.BattleTextInfoType.Parry
		}
	};

	private readonly List<ActiveEntry> m_activeEntries = new List<ActiveEntry>();

	private readonly List<ActiveEntry> m_dismissingEntries = new List<ActiveEntry>();

	private readonly ActiveEntry[] m_activeDamageEntry = new ActiveEntry[9];

	private readonly int[] m_pendingLayer = new int[9];

	public override void BindComponent()
	{
		base.BindComponent();
		m_layout = bind.GetComponent<RectTransform>("layout");
		m_pool = bind.GetComponent<RectTransform>("pool");
		m_eventText1 = bind.GetComponent<RectTransform>("eventText1");
		m_eventText2 = bind.GetComponent<RectTransform>("eventText2");
		m_eventText3 = bind.GetComponent<RectTransform>("eventText3");
		m_eventText4 = bind.GetComponent<RectTransform>("eventText4");
		m_damageText1 = bind.GetComponent<RectTransform>("damageText1");
		m_damageText2 = bind.GetComponent<RectTransform>("damageText2");
		m_damageText3 = bind.GetComponent<RectTransform>("damageText3");
		m_damageText4 = bind.GetComponent<RectTransform>("damageText4");
		m_damageText5 = bind.GetComponent<RectTransform>("damageText5");
		m_damageText6 = bind.GetComponent<RectTransform>("damageText6");
		m_damageText7 = bind.GetComponent<RectTransform>("damageText7");
		m_damageText8 = bind.GetComponent<RectTransform>("damageText8");
		m_damageText9 = bind.GetComponent<RectTransform>("damageText9");
	}

	private static float EaseInOutQuint(float t)
	{
		if (!(t < 0.5f))
		{
			return 1f - Mathf.Pow(-2f * t + 2f, 5f) / 2f;
		}
		return 16f * t * t * t * t * t;
	}

	private void OnBattleEventInfo(BaseEventArgs arg)
	{
		ModuleBattleTextInfoEventArgs e = arg as ModuleBattleTextInfoEventArgs;
		OnBattleEvent(e.type);
	}

	private void onRebound(BaseEventArgs arg)
	{
		foreach (int item in (arg as SkillReboundEventArgs).skillTag)
		{
			if (SKILL_TAG_LIST.TryGetValue(item, out var value))
			{
				OnBattleEvent(value);
			}
		}
	}

	private (RectTransform go, BattleInfoEventText module) AcquireEventText(int typeIdx)
	{
		Queue<(RectTransform, BattleInfoEventText)> val = m_eventPool[typeIdx];
		if (val.Count > 0)
		{
			(RectTransform, BattleInfoEventText) result = val.Dequeue();
			result.Item1.SetParent(m_layout, worldPositionStays: false);
			result.Item1.gameObject.SetActive(value: true);
			return result;
		}
		RectTransform rectTransform = Object.Instantiate(m_eventTemplates[typeIdx], m_layout);
		rectTransform.gameObject.SetActive(value: true);
		BattleInfoEventText battleInfoEventText = new BattleInfoEventText();
		battleInfoEventText.Initialize(rectTransform.GetChild(0).gameObject);
		UIEntityRegistry.RunBevSystem(battleInfoEventText, EUIStatus.Opened);
		UIEntityRegistry.RunBevSystem(battleInfoEventText, EUIStatus.Showed);
		return (go: rectTransform, module: battleInfoEventText);
	}

	private void ReturnEventText(int typeIdx, RectTransform go, BattleInfoEventText module)
	{
		go.SetParent(m_pool, worldPositionStays: false);
		go.gameObject.SetActive(value: false);
		m_eventPool[typeIdx].Enqueue((go, module));
	}

	private void OnBattleEvent(BattleInfoEventText.BattleTextInfoType type)
	{
		var (go, battleInfoEventText) = AcquireEventText((int)type);
		battleInfoEventText.SetType(type);
		battleInfoEventText.PlayShowAnim();
		PushEntry(new ActiveEntry
		{
			go = go,
			leftTime = 3f,
			eventModule = battleInfoEventText,
			animTime = -1f
		});
	}

	private void OnStackEffectDamage(BaseEventArgs arg)
	{
		ModuleBattleTextInfoDamageArgs moduleBattleTextInfoDamageArgs = arg as ModuleBattleTextInfoDamageArgs;
		if (moduleBattleTextInfoDamageArgs.type == EDamageElementalType.None)
		{
			return;
		}
		int num = (int)(moduleBattleTextInfoDamageArgs.type - 1);
		m_pendingLayer[num] += moduleBattleTextInfoDamageArgs.layer;
		if (moduleBattleTextInfoDamageArgs.damage <= 0f)
		{
			return;
		}
		int num2 = m_pendingLayer[num];
		m_pendingLayer[num] = 0;
		ActiveEntry activeEntry = m_activeDamageEntry[num];
		if (activeEntry != null)
		{
			if (activeEntry.leftTime < 1f)
			{
				activeEntry.leftTime = 1f;
			}
			activeEntry.damage += moduleBattleTextInfoDamageArgs.damage;
			activeEntry.layer += num2;
			activeEntry.damageModule.SetInfo(moduleBattleTextInfoDamageArgs.type, activeEntry.damage, activeEntry.layer);
			if (activeEntry.isDismissing)
			{
				activeEntry.isDismissing = false;
				m_dismissingEntries.Remove(activeEntry);
			}
			m_activeEntries.Remove(activeEntry);
			m_activeEntries.Insert(0, activeEntry);
			StartMoveAnimForPushed();
		}
		else
		{
			RectTransform rectTransform = m_damageTexts[num];
			BattleInfoDamageText battleInfoDamageText = m_damageModules[num];
			battleInfoDamageText.ResetState();
			battleInfoDamageText.SetInfo(moduleBattleTextInfoDamageArgs.type, moduleBattleTextInfoDamageArgs.damage, num2);
			battleInfoDamageText.PlayShowAnim();
			rectTransform.gameObject.SetActive(value: true);
			ActiveEntry activeEntry2 = new ActiveEntry
			{
				go = rectTransform,
				leftTime = 3f,
				damageModule = battleInfoDamageText,
				damage = moduleBattleTextInfoDamageArgs.damage,
				layer = num2,
				animTime = -1f
			};
			m_activeDamageEntry[num] = activeEntry2;
			PushEntry(activeEntry2);
		}
	}

	private void PushEntry(ActiveEntry newEntry)
	{
		m_activeEntries.Insert(0, newEntry);
		for (int num = m_activeEntries.Count - 1; num >= SLOT_POSITIONS.Length; num--)
		{
			ActiveEntry activeEntry = m_activeEntries.get_Item(num);
			if (!activeEntry.isDismissing)
			{
				DismissEntry(activeEntry);
				m_dismissingEntries.Add(activeEntry);
			}
			m_activeEntries.RemoveAt(num);
		}
		StartMoveAnimForPushed();
	}

	private void StartMoveAnimForPushed()
	{
		Vector2[] array = (AppConfigManager.IsMobilePlatformForUI ? MOBILE_SLOT_POSITIONS : SLOT_POSITIONS);
		ActiveEntry activeEntry = m_activeEntries.get_Item(0);
		activeEntry.go.SetParent(m_layout, worldPositionStays: false);
		activeEntry.go.anchoredPosition = array[0];
		activeEntry.animTime = -1f;
		for (int i = 1; i < m_activeEntries.Count; i++)
		{
			ActiveEntry activeEntry2 = m_activeEntries.get_Item(i);
			Vector2 animFrom = (activeEntry2.IsAnimating ? Vector2.Lerp(activeEntry2.animFrom, activeEntry2.animTo, EaseInOutQuint(activeEntry2.animTime / 0.33f)) : activeEntry2.go.anchoredPosition);
			activeEntry2.animFrom = animFrom;
			activeEntry2.animTo = array[i];
			activeEntry2.animTime = 0f;
		}
	}

	private void DismissEntry(ActiveEntry entry)
	{
		if (entry.damageModule != null)
		{
			entry.damageModule.PlayDismissAnim();
		}
		if (entry.eventModule != null)
		{
			entry.eventModule.PlayDismissAnim();
		}
		entry.isDismissing = true;
	}

	private void PlayDismissAnim(RectTransform go)
	{
	}

	public override void Created()
	{
		m_damageTexts = new RectTransform[9] { m_damageText1, m_damageText2, m_damageText3, m_damageText4, m_damageText5, m_damageText6, m_damageText7, m_damageText8, m_damageText9 };
		m_damageModules = new BattleInfoDamageText[m_damageTexts.Length];
		for (int i = 0; i < m_damageTexts.Length; i++)
		{
			BattleInfoDamageText battleInfoDamageText = new BattleInfoDamageText();
			battleInfoDamageText.Initialize(m_damageTexts[i].GetChild(0).gameObject);
			UIEntityRegistry.RunBevSystem(battleInfoDamageText, EUIStatus.Opened);
			UIEntityRegistry.RunBevSystem(battleInfoDamageText, EUIStatus.Showed);
			m_damageModules[i] = battleInfoDamageText;
		}
		m_eventTemplates = new RectTransform[4] { m_eventText1, m_eventText2, m_eventText3, m_eventText4 };
		for (int j = 0; j < m_eventTemplates.Length; j++)
		{
			m_eventPool[j] = new Queue<(RectTransform, BattleInfoEventText)>();
			m_eventTemplates[j].SetParent(m_pool, worldPositionStays: false);
			m_eventTemplates[j].gameObject.SetActive(value: false);
		}
	}

	public override void OnOpen()
	{
		RegisterListeners();
	}

	public void OnUpdate(float time)
	{
		if (TimeManager.pause)
		{
			return;
		}
		for (int num = m_dismissingEntries.Count - 1; num >= 0; num--)
		{
			ActiveEntry activeEntry = m_dismissingEntries.get_Item(num);
			if ((activeEntry.damageModule == null || !activeEntry.damageModule.IsAnimPlaying()) && (activeEntry.eventModule == null || !activeEntry.eventModule.IsAnimPlaying()))
			{
				if (activeEntry.damageModule != null)
				{
					m_activeDamageEntry[(int)(activeEntry.damageModule.ElementalType - 1)] = null;
					activeEntry.go.SetParent(m_pool, worldPositionStays: false);
					activeEntry.go.gameObject.SetActive(value: false);
				}
				if (activeEntry.eventModule != null)
				{
					ReturnEventText((int)activeEntry.eventModule.Type, activeEntry.go, activeEntry.eventModule);
				}
				m_dismissingEntries.RemoveAt(num);
			}
		}
		for (int num2 = m_activeEntries.Count - 1; num2 >= 0; num2--)
		{
			ActiveEntry activeEntry2 = m_activeEntries.get_Item(num2);
			activeEntry2.leftTime -= time;
			if (activeEntry2.leftTime <= 0f)
			{
				DismissEntry(activeEntry2);
				m_dismissingEntries.Add(activeEntry2);
				m_activeEntries.RemoveAt(num2);
			}
		}
		for (int i = 0; i < m_activeEntries.Count; i++)
		{
			ActiveEntry activeEntry3 = m_activeEntries.get_Item(i);
			if (activeEntry3.IsAnimating)
			{
				activeEntry3.animTime += time;
				float t = Mathf.Clamp01(activeEntry3.animTime / 0.33f);
				activeEntry3.go.anchoredPosition = Vector2.Lerp(activeEntry3.animFrom, activeEntry3.animTo, EaseInOutQuint(t));
				if (activeEntry3.animTime >= 0.33f)
				{
					activeEntry3.animTime = -1f;
				}
			}
			activeEntry3.damageModule?.Tick(time);
		}
	}

	public override void OnClose()
	{
		RemoveListeners();
	}

	private void RegisterListeners()
	{
		ExternalManager.AddEvent(EExternalEventType.RefreshBattleTextModuleEvent, OnBattleEventInfo);
		ExternalManager.AddEvent(EExternalEventType.RefreshBattleTextModuleDamage, OnStackEffectDamage);
		ExternalManager.AddEvent(EExternalEventType.SkillRebound, onRebound);
	}

	private void RemoveListeners()
	{
		ExternalManager.RemoveEvent(EExternalEventType.RefreshBattleTextModuleEvent, OnBattleEventInfo);
		ExternalManager.RemoveEvent(EExternalEventType.RefreshBattleTextModuleDamage, OnStackEffectDamage);
		ExternalManager.RemoveEvent(EExternalEventType.SkillRebound, onRebound);
	}
}
