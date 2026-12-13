using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FlopGameActorController : UIControllerBase
{
	public TearlessGateGridInfo m_gridInfo;

	public ConfigDataTearlessGateEventInfo m_gateEventInfoConf;

	public ConfigDataTearlessGateBattleEventInfo m_confBattleEvent;

	public SpineActor m_monsterActor;

	public SpineActor m_monsterBufSpine;

	public List<GridMatInfo> m_preListMat = new List<GridMatInfo>();

	private int m_preEventId;

	public System.Random m_random;

	public static Vector3 m_oriLocalPos;

	private Transform m_effTransform;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	[AutoBind("./MonsterDummy", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_monsterDummy;

	[AutoBind("./MonsterDummy/Dummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dummy;

	[AutoBind("./AttributeItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_attributeItem;

	[AutoBind("./AttributeItem/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Selected", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selected;

	[AutoBind("./BossSelected", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bossSelected;

	[AutoBind("./EventIdTxt", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_eventIdTxt;

	[AutoBind("./Break", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_break;

	[AutoBind("./ImageGrass", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageGrass;

	[AutoBind("./MonsterDummy/BufDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bufDummy;

	[AutoBind("./MonsterDummy/Tag", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tag;

	[AutoBind("./MonsterDummy/Tag/ImageProgress", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bloodProgess;

	[AutoBind("./MonsterDummy/Tag/BossImageProgress", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bossImageProgress;

	[AutoBind("./MonsterDummy/Tag/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_hpText;

	[AutoBind("./MonsterDummy/Tag/ImageProgress/ImageLock", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bufMonsterIcon;

	[AutoBind("./MonsterDummy/Tag/PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propGroup;

	[AutoBind("./MonsterDummy/Tag/PropertyGroup/MonsterOrKey", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_monsterDi;

	[AutoBind("./MonsterDummy/Tag/PropertyGroup/MonsterOrKey/KeyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_monsterKey;

	[AutoBind("./MonsterDummy/Tag/PropertyGroup/MonsterOrKey/MonsterImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_monsterSign;

	[AutoBind("./MonsterDummy/Tag/PropertyGroup/Boss", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bossDi;

	[AutoBind("./MonsterDummy/Tag/PropertyGroup/Boss/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bossSign;

	[AutoBind("./MonsterDummy/Tag/PropertyGroup/Skeleton", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skeletonDi;

	[AutoBind("./MonsterDummy/Tag/PropertyGroup/Skeleton/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_skeletonSign;

	[AutoBind("./MonsterDummy/Tag/BossImageP/ImageBossLock", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bufIcon1;

	[AutoBind("./MonsterDummy/Tag/BuffGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bufIcon2;

	[AutoBind("./DropBlood", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_dropBlood;

	[AutoBind("./DropBlood/Item/TextGray", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textGray;

	[AutoBind("./DropBlood/Item/TextRed", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textRed;

	[AutoBind("./DropBlood/Item/TextWhite", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textWhite;

	[AutoBind("./DropBlood2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_dropBlood2;

	[AutoBind("./DropBlood2/Item/CriticalImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_criticalImage;

	[AutoBind("./DropBlood2/Item/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_textNum;

	[AutoBind("./AddBlood", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_addBlood;

	[AutoBind("./AddBlood/Item/TextGreen", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_addHpText;

	[AutoBind("./Key", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_key;

	[AutoBind("./MonsterDummy/Tag/PropertyGroup/UpOrDown", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_upOrDown;

	[AutoBind("./RangeImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rangeImage;

	[AutoBind("./RangeImageLight", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rangeImageLight;

	public ActorSign ActorSign
	{
		get
		{
			if (m_confBattleEvent == null)
			{
				return ActorSign.ActorSign_None;
			}
			return m_confBattleEvent.ActSign;
		}
	}

	public TearlessGateBattleGridInfo BattleGrid => m_gridInfo as TearlessGateBattleGridInfo;

	public bool IsSelect { get; private set; }

	public event Action<TearlessGateGridInfo> EventOnClick;

	public void ShowView(TearlessGateGridInfo _1)
	{
		m_gridInfo = _1;
		m_gateEventInfoConf = ConfigDataLoader.Instance.GetConfigDataTearlessGateEventInfo(m_gridInfo.EventId);
		if (m_gridInfo == null || m_gateEventInfoConf == null)
		{
			Debug.LogError("in FlopGameActorController, gateInfo or Info conf is null, eventId is" + ((m_gridInfo != null) ? m_gridInfo.EventId : 0));
		}
		else
		{
			ShowInternal();
		}
	}

	public void SetSelect(bool _1)
	{
		IsSelect = _1;
		m_bossSelected.SetActiveSafely(_1: false);
		m_selected.SetActiveSafely(_1: false);
		if (m_confBattleEvent != null && m_confBattleEvent.MonsterType == TearlessGateMonsterType.TearlessGateMonsterType_Boss)
		{
			m_bossSelected.SetActiveSafely(_1);
		}
		else
		{
			m_selected.SetActiveSafely(_1);
		}
		m_imageGrass.SetActiveSafely(_1);
	}

	public void SetSignRestraint(ActorSign _1)
	{
		int signRestraint = GetSignRestraint(_1);
		m_upOrDown.SetActiveSafely(_1: false);
		if (signRestraint != 0)
		{
			m_upOrDown.SetToUIStateExtra((signRestraint > 0) ? "Up" : "Down");
		}
	}

	public void OnHit(TearlessGateDamageViewInfo _1, FlopDamageClientInfo _1, Action _1 = null)
	{
		m_dropBlood.SetActiveSafely(_1: false);
		m_dropBlood2.SetActiveSafely(_1: false);
		TearlessGateDamageInfo damage = _1.Damage;
		_ = m_gridInfo;
		string text = "Attacked";
		if (_1 != null && _1.IsMultiple)
		{
			text = "Attacked02";
		}
		bool isDead = _1.CurrHp == 0;
		m_monsterDummy.SetToUIStateExtra(text, _1: false, _1: true, delegate
		{
			Debug.LogWarning("damangeView hp is " + _1.CurrHp);
			if (isDead)
			{
				m_tag.SetActiveSafely(_1: false);
				m_monsterDummy.SetToUIStateExtra("Disappear", _1: false, _1: true, delegate
				{
					OnDead();
					if (_1 != null)
					{
						Debug.LogWarning("Damage end ~~~~ ");
						_1();
					}
				});
			}
			else if (_1 != null)
			{
				_1();
			}
		});
		UpdateHp(_1.CurrHp, _1.MaxHp);
		if (damage._0024Ymb(TearlessGateDamageResultFlag.TearlessGateDamageResultFlag_Critical))
		{
			OnCriticalAttack(damage);
		}
		else
		{
			OnNormalAttack(damage, _1);
		}
		if (_1 != null && (_1.DamageType == SkillFormType.SkillFormType_All || _1.DamageType == SkillFormType.SkillFormType_SpecifiedTarget))
		{
			OnPlayEfx(_1.Efxld);
		}
	}

	public void OnHeal(TearlessGateHealViewInfo _1, Action _1 = null)
	{
		m_dropBlood.SetActiveSafely(_1: false);
		m_dropBlood2.SetActiveSafely(_1: false);
		_ = _1.HealInfo;
		_ = m_gridInfo;
		m_addBlood.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
		m_addHpText.text = _1.HealInfo.HealHp.ToString();
		Singleton<TimerManager>.Instance.Start(0.1f, () =>
		{
			UpdateHp(_1.Hp, _1.MaxHp);
		});
	}

	private void OnDead()
	{
		if (m_effTransform != null)
		{
			Singleton<ParticleManager>.Instance._0024COb(m_effTransform);
		}
		m_effTransform = null;
		m_key.SetActiveSafely(_1: false);
		m_preEventId = 0;
		ClearBufSpine();
		gameObject.SetActiveSafely(_1: false);
	}

	public void OnPlayEfx(int _1)
	{
		if (_1 != 0)
		{
			m_effTransform = Singleton<ParticleManager>.Instance._0024BOb(new EfxOptions
			{
				EfxId = _1,
				Offset = gameObject.transform.position,
				AutoRelease = true
			});
		}
	}

	public void ShowGridChooseSel(bool _1, bool _1)
	{
		if (!_1)
		{
			m_rangeImage.SetActiveSafely(_1: false);
			m_rangeImageLight.SetActiveSafely(_1: false);
			return;
		}
		m_rangeImage.SetActiveSafely(!_1);
		m_rangeImageLight.SetActiveSafely(_1);
		FlopGameUtils.ResetTween(m_rangeImage.gameObject);
		FlopGameUtils.ResetTween(m_rangeImageLight.gameObject);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClick);
		m_dropBlood.SetActiveSafely(_1: false);
		m_oriLocalPos = m_tag.transform.localPosition;
	}

	private void ShowInternal()
	{
		if (m_preEventId != m_gateEventInfoConf.ID)
		{
			ClearCharActor();
			if (m_gateEventInfoConf != null)
			{
				m_monsterActor = CreateSpine(m_gateEventInfoConf.EventIcon, m_dummy.gameObject, m_gateEventInfoConf.EventIconScale);
			}
		}
		m_preEventId = m_gateEventInfoConf.ID;
		m_monsterDummy.SetActiveSafely(_1: true);
		m_monsterDummy.GetComponent<CanvasGroup>().alpha = 1f;
		m_monsterDummy.StopStateChanging(true, true);
		m_key.SetActiveSafely(m_gateEventInfoConf.IsKeyMonster);
		m_tag.SetActiveSafely(_1: false);
		m_dropBlood2.SetActiveSafely(_1: false);
		m_dropBlood.SetActiveSafely(_1: false);
		m_attributeItem.SetActiveSafely(_1: false);
		m_break.SetActiveSafely(_1: false);
		ClearBufSpine();
		if (m_gridInfo is TearlessGateBattleGridInfo)
		{
			UpdateBattleTag();
			UpdateTagPos();
		}
		SetSelect(_1: false);
		UpdateImageGrass();
	}

	private void UpdateImageGrass()
	{
		TearlessGateLevelInfo tearlessGateLevelInfo = GameStaticVar.gamePlayer._0024PCD();
		RepeatedField<GridMatInfo> gridMaterial = ConfigDataLoader.Instance.GetConfigDataTearlessGateLevelInfo(tearlessGateLevelInfo.LevelConfId).GridMaterial;
		if (gridMaterial == null || gridMaterial.Count == 0 || (m_random != null && gridMaterial.Equals(m_preListMat)))
		{
			return;
		}
		m_random = new System.Random(m_gridInfo.Pos._0024yEb());
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (GridMatInfo item in gridMaterial)
		{
			dictionary.Add(item.Id, item.Weight);
		}
		int randomBumberByAccumulateWeight = m_random.GetRandomBumberByAccumulateWeight(dictionary);
		ConfigDataTearlessGateLevelGridBg configDataTearlessGateLevelGridBg = ConfigDataLoader.Instance.GetConfigDataTearlessGateLevelGridBg(randomBumberByAccumulateWeight);
		if (configDataTearlessGateLevelGridBg != null && !string.IsNullOrEmpty(configDataTearlessGateLevelGridBg.Res))
		{
			m_imageGrass.sprite = AssetUtility.GetSprite(configDataTearlessGateLevelGridBg.Res);
		}
		m_preListMat = gridMaterial;
	}

	private void UpdateBattleTag()
	{
		TearlessGateBattleGridInfo tearlessGateBattleGridInfo = m_gridInfo as TearlessGateBattleGridInfo;
		List<int> bufIds = tearlessGateBattleGridInfo.BufIds;
		UpdateHp(tearlessGateBattleGridInfo.Hp, tearlessGateBattleGridInfo.MaxHp);
		m_break.SetActiveSafely(tearlessGateBattleGridInfo._0024Zmb());
		m_confBattleEvent = tearlessGateBattleGridInfo._0024DMb();
		UpdateSign();
		UpdateBufIcon(tearlessGateBattleGridInfo.BufIds);
		UpdateBufSpine(bufIds);
	}

	private void UpdateBufSpine(List<int> _1)
	{
		int num = int.MinValue;
		string text = string.Empty;
		foreach (int item in _1)
		{
			ConfigDataTearlessGateBufInfo configDataTearlessGateBufInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateBufInfo(item);
			if (configDataTearlessGateBufInfo.BufSpineProperty > num && !string.IsNullOrEmpty(configDataTearlessGateBufInfo.BufSpine))
			{
				num = configDataTearlessGateBufInfo.BufSpineProperty;
				text = configDataTearlessGateBufInfo.BufSpine;
			}
		}
		m_monsterBufSpine = CreateSpine(text, m_bufDummy, m_gateEventInfoConf.EventIconScale);
	}

	private void UpdateBufIcon(List<int> _1)
	{
		m_bufIcon2.SetActiveSafely(_1: false);
		string text = string.Empty;
		int num = int.MinValue;
		foreach (int item in _1)
		{
			ConfigDataTearlessGateBufInfo configDataTearlessGateBufInfo = ConfigDataLoader.Instance.GetConfigDataTearlessGateBufInfo(item);
			if (configDataTearlessGateBufInfo.BufSpineProperty > num && !string.IsNullOrEmpty(configDataTearlessGateBufInfo.Icon))
			{
				num = configDataTearlessGateBufInfo.BufSpineProperty;
				text = configDataTearlessGateBufInfo.Icon;
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			m_bufIcon2.SetActiveSafely(_1: true);
			m_bufIcon2.sprite = AssetUtility.GetSprite(text);
		}
		UpdateLockHpBufIcon();
	}

	private void UpdateLockHpBufIcon()
	{
		m_bufIcon1.SetActiveSafely(_1: false);
		m_bufMonsterIcon.SetActiveSafely(_1: false);
		TearlessGateMonster tearlessGateMonster = GameStaticVar.gamePlayer._0024jce(m_gridInfo.Pos);
		if (tearlessGateMonster == null)
		{
			return;
		}
		List<TearlessGateBufMonster_HpLock> list = tearlessGateMonster._0024Dnc<TearlessGateBufMonster_HpLock>(TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_HpLock);
		float num = (float)BattleGrid.Hp / (float)BattleGrid.MaxHp * 10000f;
		bool flag = false;
		if (list != null)
		{
			foreach (TearlessGateBufMonster_HpLock item in list)
			{
				if (num <= (float)item._0024nMc())
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			List<TearlessGateBufMonster_Invincible> list2 = tearlessGateMonster._0024Dnc<TearlessGateBufMonster_Invincible>(TearlessGateBufFuncType.TearlessGateBufFuncType_Monster_Invincible);
			if (list2 != null)
			{
				foreach (TearlessGateBufMonster_Invincible item2 in list2)
				{
					if (num <= (float)item2._0024oMc())
					{
						flag = true;
						break;
					}
				}
			}
		}
		m_bufIcon1.SetActiveSafely(flag);
		m_bufMonsterIcon.SetActiveSafely(flag);
		string text = (flag ? "Assets/GameProject/RuntimeAssets/UI/UIImage/DoorWithoutTears_ABS/Suoxue_02.png@Suoxue_02" : "Assets/GameProject/RuntimeAssets/UI/UIImage/DoorWithoutTears_ABS/Biaozhi_01.png@Biaozhi_01");
		m_bloodProgess.sprite = AssetUtility.GetSprite(text);
		m_bossImageProgress.sprite = AssetUtility.GetSprite(text);
	}

	private void ClearBufSpine()
	{
		if (m_monsterBufSpine != null)
		{
			GameObject obj = m_monsterBufSpine.gameObject;
			UnityEngine.Object.Destroy(m_monsterBufSpine);
			UnityEngine.Object.DestroyImmediate(obj);
		}
		m_monsterBufSpine = null;
	}

	private void UpdateTagPos()
	{
		if (m_confBattleEvent != null)
		{
			m_tag.transform.localPosition = m_oriLocalPos + new Vector3(0f, m_confBattleEvent.HpDisplayYOffset, 0f);
		}
	}

	private void UpdateSign()
	{
		m_tag.SetActiveSafely(_1: false);
		m_bossDi.SetActiveSafely(_1: false);
		m_monsterDi.SetActiveSafely(_1: false);
		m_skeletonDi.SetActiveSafely(_1: false);
		if (m_confBattleEvent != null)
		{
			string signIcon = m_confBattleEvent.SignIcon;
			string text = string.Empty;
			if (m_confBattleEvent.ActSign != ActorSign.ActorSign_Unknow)
			{
				text = ConfigDataLoader.Instance.GetConfigDataActorSignInfo((int)m_confBattleEvent.ActSign).NormalIconPath;
			}
			string empty = string.Empty;
			if (m_confBattleEvent.MonsterType == TearlessGateMonsterType.TearlessGateMonsterType_Boss)
			{
				empty = "Boss";
				m_bossDi.SetActiveSafely(_1: true);
				m_bossSign.sprite = AssetUtility.GetSprite(signIcon);
				m_bossDi.sprite = AssetUtility.GetSprite(text);
			}
			else if (m_confBattleEvent.MonsterType == TearlessGateMonsterType.TearlessGateMonsterType_Elite)
			{
				empty = "MonsterOrKey";
				m_monsterDi.SetActiveSafely(_1: true);
				m_monsterKey.SetActiveSafely(_1: false);
				m_monsterDi.sprite = AssetUtility.GetSprite(text);
				m_monsterSign.sprite = AssetUtility.GetSprite(signIcon);
			}
			else
			{
				empty = "Skeleton";
				m_skeletonDi.SetActiveSafely(_1: true);
				m_skeletonSign.sprite = AssetUtility.GetSprite(signIcon);
				m_skeletonDi.sprite = AssetUtility.GetSprite(text);
			}
			m_tag.SetToUIStateExtra(empty);
			UIUtility.SetWeakComp(m_propGroup.gameObject);
		}
	}

	private void UpdateHp(int _1, int _1)
	{
		m_tag.SetActiveSafely(_1: true);
		m_hpText.text = $"{_1}/{_1}";
		float fillAmount = (float)_1 / (float)_1;
		m_bloodProgess.fillAmount = fillAmount;
		m_bossImageProgress.fillAmount = fillAmount;
	}

	public void ClearCharActor()
	{
		if (m_monsterActor != null)
		{
			GameObject obj = m_monsterActor.gameObject;
			UnityEngine.Object.Destroy(m_monsterActor);
			UnityEngine.Object.DestroyImmediate(obj);
		}
		m_monsterActor = null;
	}

	private SpineActor CreateSpine(string _1, GameObject _1, int _1 = 0)
	{
		if (_1 == null || string.IsNullOrEmpty(_1))
		{
			Debug.LogWarning("In CreateSpine, get spine error !!! , res is " + _1);
			return null;
		}
		SpineActor orAddComponent = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(_1), _1.transform).GetOrAddComponent<SpineActor>();
		_1 = ((_1 <= 0) ? 100 : _1);
		float num = (float)_1 / 100f;
		_1.transform.localScale = new Vector3(num, num, num);
		orAddComponent.Init();
		return orAddComponent;
	}

	private void OnClick()
	{
		if (EventOnClick != null)
		{
			EventOnClick(m_gridInfo);
		}
	}

	private void OnNormalAttack(TearlessGateDamageInfo _1, FlopDamageClientInfo _1, Action _1 = null)
	{
		m_dropBlood.SetToUIStateExtra("Show", _1: false, _1: true, delegate
		{
		});
		string text = _1.Damage.ToString();
		m_textGray.text = text;
		m_textRed.text = text;
		m_textWhite.text = text;
		m_textGray.SetActiveSafely(_1: false);
		m_textRed.SetActiveSafely(_1: false);
		m_textWhite.SetActiveSafely(_1: false);
		ActorSign actorSign = _1?.Sign ?? ActorSign.ActorSign_None;
		switch (GetSignRestraint(actorSign))
		{
		case 1:
			m_textRed.SetActiveSafely(_1: true);
			break;
		case 0:
			m_textWhite.SetActiveSafely(_1: true);
			break;
		default:
			m_textGray.SetActiveSafely(_1: true);
			break;
		}
	}

	private void OnCriticalAttack(TearlessGateDamageInfo _1, Action _1 = null)
	{
		m_dropBlood2.SetToUIStateExtra("Show");
		m_textNum.text = _1.Damage.ToString();
	}

	private int GetSignRestraint(ActorSign _1)
	{
		return FlopGameUtils.GetSignRestraint(_1, ActorSign);
	}
}
