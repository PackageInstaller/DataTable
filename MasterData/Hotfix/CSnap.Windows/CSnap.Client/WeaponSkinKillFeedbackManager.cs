using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using Main.Client;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class WeaponSkinKillFeedbackManager
{
	public class KillTraceData : IRecycle
	{
		public int state;

		public uint aliveKillNum;

		public int weaponSkinId;

		public uint castPlayerEntityId;

		public uint killCreditPlayerEntityId;

		public int time;

		public KillBroadcastItemView itemView;

		public void OnDestroy()
		{
		}

		public void OnGet()
		{
			state = 0;
			aliveKillNum = 0u;
			weaponSkinId = 0;
			castPlayerEntityId = 0u;
			killCreditPlayerEntityId = 0u;
			time = 0;
			itemView = null;
		}

		public void OnRelease()
		{
			state = 0;
			aliveKillNum = 0u;
			weaponSkinId = 0;
			castPlayerEntityId = 0u;
			killCreditPlayerEntityId = 0u;
			time = 0;
			itemView = null;
		}

		public void OnUpdate(float deltaTime)
		{
			if (state == 0)
			{
				if (castPlayerEntityId != 0 || killCreditPlayerEntityId != 0)
				{
					PlayKillAnim();
				}
				else
				{
					PlayAnim("Ani_BattleKillTipsPanelController_In");
				}
				state = 1;
			}
			else if (state == 1)
			{
				if (!IsAnimPlaying())
				{
					time += (int)(deltaTime * 1000f);
					if (time >= 3000)
					{
						PlayAnim("Ani_BattleKillTipsPanelController_Out");
						state = 2;
					}
				}
			}
			else if (state == 2 && !IsAnimPlaying())
			{
				state = 3;
			}
		}

		public void PlayAnim(string animName)
		{
			if (itemView != null)
			{
				itemView.PlayAnim(animName);
			}
		}

		public void PlayKillAnim()
		{
			if (itemView != null)
			{
				if (string.IsNullOrEmpty(itemView.animKillTips))
				{
					itemView.PlayAnim("Ani_BattleKillTipsPanelController_In");
				}
				else
				{
					itemView.PlayAnim(itemView.animKillTips);
				}
			}
		}

		public bool IsAnimPlaying()
		{
			if (itemView != null)
			{
				return itemView.IsAnimPlaying();
			}
			return false;
		}
	}

	private bool _bInit;

	private int _curWeaponSkinId;

	private WeaponSkinKillFeedbackItemView _curKillElitItemView;

	private WeaponSkinKillFeedbackItemView _defaultKillElitItemView;

	private Dictionary<int, WeaponSkinKillFeedbackItemView> _dicKillElitItemViewPool;

	private const string K_DEFAULT_KILLELIT_ITEMVIEW = "BattleKillElitItemView";

	private WeaponSkinKillFeedbackItemView _curKillFeedbackItemView;

	private WeaponSkinKillFeedbackItemView _defaultKillFeedbackItemView;

	private Dictionary<int, WeaponSkinKillFeedbackItemView> _dicKillFeedbackItemViewPool;

	private const string K_DEFAULT_KILLFEEDBACK_ITEMVIEW = "KillFeedBackPanelController";

	private const string K_DEFAULT_KILLTIP_ITEMVIEW = "BattleKillTipsItem";

	private List<KillTraceData> _listKillTraceData;

	private Dictionary<int, List<KillBroadcastItemView>> _dicKillBroadcastItemViewPool;

	private static string[] streakKillTxt = new string[6] { "", "Ⅰ", "Ⅱ", "Ⅲ", "Ⅳ", "Ⅴ" };

	public void OnInit()
	{
		if (!_bInit)
		{
			_dicKillElitItemViewPool = CollectionPool<Dictionary<int, WeaponSkinKillFeedbackItemView>, KeyValuePair<int, WeaponSkinKillFeedbackItemView>>.Get();
			_dicKillFeedbackItemViewPool = CollectionPool<Dictionary<int, WeaponSkinKillFeedbackItemView>, KeyValuePair<int, WeaponSkinKillFeedbackItemView>>.Get();
			_dicKillBroadcastItemViewPool = CollectionPool<Dictionary<int, List<KillBroadcastItemView>>, KeyValuePair<int, List<KillBroadcastItemView>>>.Get();
			_listKillTraceData = CollectionPool<List<KillTraceData>, KillTraceData>.Get();
			_bInit = true;
		}
	}

	public void OnRelease()
	{
		_bInit = false;
		_curWeaponSkinId = 0;
		_curKillElitItemView = null;
		_defaultKillElitItemView = null;
		if (_dicKillElitItemViewPool != null)
		{
			foreach (KeyValuePair<int, WeaponSkinKillFeedbackItemView> item in _dicKillElitItemViewPool)
			{
				ReleasePrefab(item.Value.gameObject);
			}
			CollectionPool<Dictionary<int, WeaponSkinKillFeedbackItemView>, KeyValuePair<int, WeaponSkinKillFeedbackItemView>>.Release(_dicKillElitItemViewPool);
			_dicKillElitItemViewPool = null;
		}
		_curKillFeedbackItemView = null;
		_defaultKillFeedbackItemView = null;
		if (_dicKillFeedbackItemViewPool != null)
		{
			foreach (KeyValuePair<int, WeaponSkinKillFeedbackItemView> item2 in _dicKillFeedbackItemViewPool)
			{
				ReleasePrefab(item2.Value.gameObject);
			}
			CollectionPool<Dictionary<int, WeaponSkinKillFeedbackItemView>, KeyValuePair<int, WeaponSkinKillFeedbackItemView>>.Release(_dicKillFeedbackItemViewPool);
			_dicKillFeedbackItemViewPool = null;
		}
		if (_dicKillBroadcastItemViewPool != null)
		{
			foreach (KeyValuePair<int, List<KillBroadcastItemView>> item3 in _dicKillBroadcastItemViewPool)
			{
				foreach (KillBroadcastItemView item4 in item3.Value)
				{
					ReleasePrefab(item4.gameObject);
				}
				CollectionPool<List<KillBroadcastItemView>, KillBroadcastItemView>.Release(item3.Value);
			}
			CollectionPool<Dictionary<int, List<KillBroadcastItemView>>, KeyValuePair<int, List<KillBroadcastItemView>>>.Release(_dicKillBroadcastItemViewPool);
			_dicKillBroadcastItemViewPool = null;
		}
		if (_listKillTraceData == null)
		{
			return;
		}
		foreach (KillTraceData listKillTraceDatum in _listKillTraceData)
		{
			ReleasePrefab(listKillTraceDatum.itemView.gameObject);
			GenericPool<KillTraceData>.Release(listKillTraceDatum);
		}
		CollectionPool<List<KillTraceData>, KillTraceData>.Release(_listKillTraceData);
		_listKillTraceData = null;
	}

	public void OnUpdate(float deltaTime)
	{
		UpdateKillElit(deltaTime);
		UpdateKillFeedback(deltaTime);
		UpdateKillTips(deltaTime);
	}

	public void OnLobbyUpdate(float deltaTime)
	{
		UpdateKillElit(deltaTime);
		UpdateKillFeedback(deltaTime);
	}

	private GameObject LoadPrefab(string path, RectTransform parent)
	{
		GameObject gameObject = null;
		gameObject = ((Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 3) ? CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetPoolService().GetDefault().Spawn(path, parent)
			.GetGameObject() : AssetFacade4Lobby.InstantiateGameObject(path, parent));
		if (gameObject != null)
		{
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localEulerAngles = Vector3.zero;
		}
		return gameObject;
	}

	private void ReleasePrefab(GameObject gObj)
	{
		if (!(gObj == null))
		{
			if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 3)
			{
				Object.Destroy(gObj);
			}
			else
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetPoolService()?.GetDefault().Release(gObj);
			}
		}
	}

	private WeaponSkinsHUD GetTbWeaponSkinsHUD(int weaponSkinId)
	{
		return ((Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 3) ? PbConfigManager.GetTables() : CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetPbConfigService().GetTables()).TbWeaponSkinsHUD.Get(weaponSkinId);
	}

	public void PlayKillElit(int weaponSkinId, RectTransform parent)
	{
		if (!_bInit)
		{
			return;
		}
		if (_curKillElitItemView != null)
		{
			_curKillElitItemView.canvasGroup.alpha = 0f;
		}
		_curWeaponSkinId = weaponSkinId;
		WeaponSkinsHUD tbWeaponSkinsHUD = GetTbWeaponSkinsHUD(weaponSkinId);
		if (!_dicKillElitItemViewPool.TryGetValue(weaponSkinId, out var value))
		{
			if (tbWeaponSkinsHUD != null && !string.IsNullOrEmpty(tbWeaponSkinsHUD.PveKillNotice))
			{
				GameObject gameObject = LoadPrefab(tbWeaponSkinsHUD.PveKillNotice, parent);
				if (gameObject != null)
				{
					value = gameObject.GetComponent<WeaponSkinKillFeedbackItemView>();
				}
				if (value != null)
				{
					_dicKillElitItemViewPool.set_Item(weaponSkinId, value);
				}
			}
			if (value == null)
			{
				if (_defaultKillElitItemView == null)
				{
					GameObject gameObject2 = LoadPrefab("BattleKillElitItemView", parent);
					if (gameObject2 != null)
					{
						_defaultKillElitItemView = gameObject2.GetComponent<WeaponSkinKillFeedbackItemView>();
					}
				}
				value = _defaultKillElitItemView;
			}
		}
		value.canvasGroup.alpha = 1f;
		_curKillElitItemView = value;
		_curKillElitItemView.anim.Play();
	}

	public void StopKillElit()
	{
		if (_curKillElitItemView != null)
		{
			_curKillElitItemView.PlayFadeOut();
		}
	}

	public void SetKillElitShow(bool bIsShow)
	{
		if (_curKillElitItemView != null)
		{
			UIUtils.SetActive(_curKillElitItemView.gameObject, bIsShow);
		}
	}

	private void UpdateKillElit(float deltaTime)
	{
		if (_curKillElitItemView != null && !_curKillElitItemView.anim.isPlaying && _curKillElitItemView.WaitingFadeOut)
		{
			_curKillElitItemView.PlayFadeOut();
			_curKillElitItemView.WaitingFadeOut = false;
		}
	}

	public void PlayKillFeedback(int weaponSkinId, uint killStreak, RectTransform parent)
	{
		if (!_bInit)
		{
			return;
		}
		if (_curKillFeedbackItemView != null)
		{
			_curKillFeedbackItemView.canvasGroup.alpha = 0f;
		}
		_curWeaponSkinId = weaponSkinId;
		WeaponSkinsHUD tbWeaponSkinsHUD = GetTbWeaponSkinsHUD(weaponSkinId);
		if (!_dicKillFeedbackItemViewPool.TryGetValue(weaponSkinId, out var value))
		{
			if (tbWeaponSkinsHUD != null && !string.IsNullOrEmpty(tbWeaponSkinsHUD.KillFeedback))
			{
				GameObject gameObject = LoadPrefab(tbWeaponSkinsHUD.KillFeedback, parent);
				if (gameObject != null)
				{
					value = gameObject.GetComponent<WeaponSkinKillFeedbackItemView>();
				}
				if (value != null)
				{
					_dicKillFeedbackItemViewPool.set_Item(weaponSkinId, value);
					value.RefreshUIComp();
				}
			}
			if (value == null)
			{
				if (_defaultKillFeedbackItemView == null)
				{
					GameObject gameObject2 = LoadPrefab("KillFeedBackPanelController", parent);
					if (gameObject2 != null)
					{
						_defaultKillFeedbackItemView = gameObject2.GetComponent<WeaponSkinKillFeedbackItemView>();
					}
				}
				value = _defaultKillFeedbackItemView;
				if (value != null)
				{
					value.RefreshUIComp();
				}
			}
		}
		if (value != null)
		{
			value.canvasGroup.alpha = 1f;
			value.StopCurAnimAndPlay(killStreak - 1);
			PostVFXEvent(killStreak, tbWeaponSkinsHUD);
			value.PlayCountStateAnim(killStreak);
			value.PlayKillAudio(killStreak - 1);
		}
		_curKillFeedbackItemView = value;
	}

	public void PlayLobbyKillFeedback(int weaponSkinId, uint killStreak, RectTransform parent)
	{
		PlayKillFeedback(weaponSkinId, killStreak, parent);
		if (_curKillFeedbackItemView != null)
		{
			_curKillFeedbackItemView.transform.localPosition = new Vector3(-500f, 200f);
			_curKillFeedbackItemView.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
		}
	}

	public void StopKillFeedBack()
	{
		if (_curKillFeedbackItemView != null)
		{
			_curKillFeedbackItemView.PlayFadeOut();
		}
	}

	public void SetKillFeedBackShow(bool bIsShow)
	{
		if (_curKillFeedbackItemView != null)
		{
			UIUtils.SetActive(_curKillFeedbackItemView.gameObject, bIsShow);
		}
	}

	private void PostVFXEvent(uint killStreak, WeaponSkinsHUD tbWeaponSkinHUD)
	{
		if (killStreak != 0)
		{
			int num = (int)(killStreak - 1);
			if (tbWeaponSkinHUD != null && tbWeaponSkinHUD.FeedbackVoice != null && num < tbWeaponSkinHUD.FeedbackVoice.Count)
			{
				AudioManager.Instance.PostVFXEvent(tbWeaponSkinHUD.FeedbackVoice.get_Item(num));
			}
		}
	}

	private void UpdateKillFeedback(float deltaTime)
	{
		if (_curKillFeedbackItemView != null && !_curKillFeedbackItemView.anim.isPlaying && _curKillFeedbackItemView.WaitingFadeOut)
		{
			_curKillFeedbackItemView.PlayFadeOut();
			_curKillFeedbackItemView.WaitingFadeOut = false;
		}
	}

	public void PlayBattleKillTip(DeathInfoReliableMsg notify, RectTransform parent, UILayoutGroup layoutGroup)
	{
		if (!_bInit)
		{
			return;
		}
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!GameModeUtils.IsPVPMode(world))
		{
			return;
		}
		PlayerPropertyAvartarComponent playerPropertyAvartarComponent = null;
		Entity entity = world.GetEntity(notify.KilledRoleEntity);
		uint num = 0u;
		uint num2 = 0u;
		uint num3 = 0u;
		if (entity != null)
		{
			RoleAvatarInfoComponent component = entity.GetComponent<RoleAvatarInfoComponent, Game>();
			if (component != null)
			{
				num2 = component.PlayerEntityId;
				Entity entity2 = world.GetEntity(component.PlayerEntityId);
				if (entity2 != null)
				{
					playerPropertyAvartarComponent = entity2.GetComponent<PlayerPropertyAvartarComponent, Game>();
				}
			}
		}
		bool flag = entity != null && (entity.HasTag(1018) || entity.HasTag(1026) || entity.HasTag(1027));
		if (playerPropertyAvartarComponent == null && !flag)
		{
			return;
		}
		if (_listKillTraceData.Count >= 6)
		{
			RecycleKillTraceData(0);
		}
		Entity entity3 = world.GetEntity(notify.KillerEntity);
		if (entity3 == null)
		{
			return;
		}
		RoleAndWeaponSkinComponent component2 = entity3.GetComponent<RoleAndWeaponSkinComponent, Game>();
		KillBroadcastItemView killBroadcastItemView = null;
		Entity entity4 = PawnUtil.LocalPlayerEntity(world);
		if (entity4 == null)
		{
			return;
		}
		uint? num4 = entity4?.GetComponent<PlayerPropertyAvartarComponent, Game>()?.GroupId;
		int weaponSkinId = component2?.WeaponSkinId ?? 0;
		killBroadcastItemView = PopKillTipItemView(weaponSkinId, parent);
		killBroadcastItemView.transform.SetAsFirstSibling();
		if (killBroadcastItemView == null)
		{
			return;
		}
		killBroadcastItemView.RefreshUIComp();
		killBroadcastItemView.txt_caster.SetText(string.Empty);
		killBroadcastItemView.img_streakkill_bg.gameObject.SetActive(value: false);
		killBroadcastItemView.img_ObjectIcon.gameObject.SetActive(value: false);
		killBroadcastItemView.img_KilledIcon?.gameObject?.SetActive(value: false);
		layoutGroup.RefreshLayout();
		if (flag)
		{
			UIUtils.SetActive(killBroadcastItemView.txt_target.gameObject, flag: false);
			killBroadcastItemView.img_KilledIcon?.gameObject?.SetActive(value: true);
			if (entity.HasTag(1018) && killBroadcastItemView.img_KilledIcon != null)
			{
				TurretAvatarInfoComponent component3 = entity.GetComponent<TurretAvatarInfoComponent, Game>();
				if (component3 != null && component3.LinkIndexLst.Count == 0)
				{
					UIUtils.SetImageAsync(2219, killBroadcastItemView.img_KilledIcon);
				}
				else
				{
					UIUtils.SetImageAsync(2236, killBroadcastItemView.img_KilledIcon);
				}
			}
			else if (entity.HasTag(1026) && killBroadcastItemView.img_KilledIcon != null)
			{
				UIUtils.SetImageAsync(2234, killBroadcastItemView.img_KilledIcon);
			}
			else if (entity.HasTag(1027) && killBroadcastItemView.img_KilledIcon != null)
			{
				UIUtils.SetImageAsync(2235, killBroadcastItemView.img_KilledIcon);
			}
			UIUtils.SetImageAsync(2218, killBroadcastItemView.img_KillIcon);
		}
		else
		{
			UIUtils.SetActive(killBroadcastItemView.txt_target.gameObject, flag: true);
			if (num2 == entity4.ID)
			{
				killBroadcastItemView.txt_target.SetText(UIUtils.SetColorText(playerPropertyAvartarComponent.PlayerName, "b5ff47"));
			}
			else if (playerPropertyAvartarComponent.GroupId == num4)
			{
				killBroadcastItemView.txt_target.SetText(UIUtils.SetColorText(playerPropertyAvartarComponent.PlayerName, "00ffd9"));
			}
			else
			{
				killBroadcastItemView.txt_target.SetText(UIUtils.SetColorText(playerPropertyAvartarComponent.PlayerName, "ff6f6f"));
			}
			if (notify.HitGroup == EHitGroup.Head)
			{
				UIUtils.SetImageAsync(2217, killBroadcastItemView.img_KillIcon);
			}
			else
			{
				UIUtils.SetImageAsync(2218, killBroadcastItemView.img_KillIcon);
			}
		}
		RoleAvatarInfoComponent component4 = entity3.GetComponent<RoleAvatarInfoComponent, Game>();
		if (component4 != null)
		{
			num = component4.PlayerEntityId;
			Entity entity5 = world.GetEntity(component4.PlayerEntityId);
			if (entity5 != null)
			{
				PlayerPropertyAvartarComponent component5 = entity5.GetComponent<PlayerPropertyAvartarComponent, Game>();
				if (component5 != null)
				{
					if (num == entity4.ID)
					{
						killBroadcastItemView.txt_caster.SetText(UIUtils.SetColorText(component5.PlayerName, "b5ff47"));
					}
					else if (component5.GroupId == num4)
					{
						killBroadcastItemView.txt_caster.SetText(UIUtils.SetColorText(component5.PlayerName, "00ffd9"));
					}
					else
					{
						killBroadcastItemView.txt_caster.SetText(UIUtils.SetColorText(component5.PlayerName, "ff6f6f"));
					}
				}
			}
			if (!flag)
			{
				killBroadcastItemView.img_ObjectIcon.gameObject.SetActive(value: false);
			}
		}
		else
		{
			if (notify.KillCreditRoleEntity != 0)
			{
				Entity entity6 = world.GetEntity(notify.KillCreditRoleEntity);
				if (entity6 != null)
				{
					RoleAvatarInfoComponent component6 = entity6.GetComponent<RoleAvatarInfoComponent, Game>();
					if (component6 != null)
					{
						num3 = component6.PlayerEntityId;
						Entity entity7 = world.GetEntity(component6.PlayerEntityId);
						if (entity7 != null)
						{
							PlayerPropertyAvartarComponent component7 = entity7.GetComponent<PlayerPropertyAvartarComponent, Game>();
							if (component7 != null)
							{
								if (num3 == entity4.ID)
								{
									killBroadcastItemView.txt_caster.SetText(UIUtils.SetColorText(component7.PlayerName, "b5ff47"));
								}
								else if (component7.GroupId == num4)
								{
									killBroadcastItemView.txt_caster.SetText(UIUtils.SetColorText(component7.PlayerName, "00ffd9"));
								}
								else
								{
									killBroadcastItemView.txt_caster.SetText(UIUtils.SetColorText(component7.PlayerName, "ff6f6f"));
								}
							}
						}
					}
				}
			}
			killBroadcastItemView.img_streakkill_bg.gameObject.SetActive(value: false);
			if (entity3.GetComponent<MonsterInfoComponent, Game>()?.InstanceInfo != null)
			{
				killBroadcastItemView.img_ObjectIcon.gameObject.SetActive(value: true);
				if (entity3.HasTag(1018))
				{
					TurretAvatarInfoComponent component8 = entity3.GetComponent<TurretAvatarInfoComponent, Game>();
					if (component8 != null && component8.LinkIndexLst.Count == 0)
					{
						UIUtils.SetImageAsync(2219, killBroadcastItemView.img_ObjectIcon);
					}
					else
					{
						UIUtils.SetImageAsync(2236, killBroadcastItemView.img_ObjectIcon);
					}
				}
				else if (entity3.HasTag(1026))
				{
					UIUtils.SetImageAsync(2234, killBroadcastItemView.img_ObjectIcon);
				}
				else if (entity3.HasTag(1027))
				{
					UIUtils.SetImageAsync(2235, killBroadcastItemView.img_ObjectIcon);
				}
				else
				{
					UIUtils.SetImageAsync(2220, killBroadcastItemView.img_ObjectIcon);
				}
			}
		}
		if (num != 0 || num3 != 0)
		{
			killBroadcastItemView.img_streakkill_bg.gameObject.SetActive(notify.KillerStreak > 1);
			if (notify.KillerStreak < streakKillTxt.Length && killBroadcastItemView.txt_streakkill != null)
			{
				killBroadcastItemView.txt_streakkill.SetText(streakKillTxt[notify.KillerStreak]);
			}
		}
		else
		{
			killBroadcastItemView.img_streakkill_bg.gameObject.SetActive(value: false);
		}
		killBroadcastItemView.uiLayoutGroup.RefreshLayout();
		KillTraceData killTraceData = GenericPool<KillTraceData>.Get();
		killTraceData.state = 0;
		killTraceData.aliveKillNum = notify.AliveKillNum;
		killTraceData.weaponSkinId = weaponSkinId;
		killTraceData.castPlayerEntityId = num;
		killTraceData.killCreditPlayerEntityId = num3;
		killTraceData.time = 0;
		killTraceData.itemView = killBroadcastItemView;
		_listKillTraceData.Add(killTraceData);
	}

	public void PlayLobbyKillTip(int weaponSkinId, RectTransform parent)
	{
		if (!_bInit)
		{
			return;
		}
		KillBroadcastItemView killBroadcastItemView = PopKillTipItemView(weaponSkinId, parent);
		if (killBroadcastItemView != null)
		{
			killBroadcastItemView.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
			killBroadcastItemView.transform.localPosition = new Vector3(-780f, 200f, 0f);
			killBroadcastItemView.img_KillIcon.gameObject.SetActive(value: false);
			killBroadcastItemView.img_ObjectIcon.gameObject.SetActive(value: false);
			killBroadcastItemView.img_streakkill_bg.gameObject.SetActive(value: false);
			LocalizationManager.Instance.TryGetLanguage(3523uL, out var value);
			killBroadcastItemView.txt_caster.SetText(value + "\ufeff");
			LayoutRebuilder.ForceRebuildLayoutImmediate(killBroadcastItemView.txt_caster.GetComponent<RectTransform>());
			UIUtils.SetActive(killBroadcastItemView.txt_target.gameObject, flag: false);
			killBroadcastItemView.uiLayoutGroup.RefreshLayout();
			if (string.IsNullOrEmpty(killBroadcastItemView.animKillTips))
			{
				killBroadcastItemView.PlayAnim("Ani_BattleKillTipsPanelController_In");
			}
			else
			{
				killBroadcastItemView.PlayAnim(killBroadcastItemView.animKillTips);
			}
			KillTraceData killTraceData = GenericPool<KillTraceData>.Get();
			killTraceData.state = 0;
			killTraceData.aliveKillNum = 1u;
			killTraceData.weaponSkinId = weaponSkinId;
			killTraceData.castPlayerEntityId = 0u;
			killTraceData.killCreditPlayerEntityId = 0u;
			killTraceData.time = 0;
			killTraceData.itemView = killBroadcastItemView;
			_listKillTraceData.Add(killTraceData);
		}
	}

	public void StopLobbyKillTip(int weaponSkinId)
	{
		if (!_bInit)
		{
			return;
		}
		for (int num = _listKillTraceData.Count - 1; num >= 0; num--)
		{
			if (_listKillTraceData.get_Item(num).weaponSkinId == weaponSkinId)
			{
				RecycleKillTraceData(num);
			}
		}
	}

	private KillBroadcastItemView PopKillTipItemView(int weaponSkinId, RectTransform parent)
	{
		KillBroadcastItemView killBroadcastItemView = null;
		if (_dicKillBroadcastItemViewPool.TryGetValue(weaponSkinId, out var value))
		{
			if (value.Count > 0)
			{
				killBroadcastItemView = value.get_Item(value.Count - 1);
				value.RemoveAt(value.Count - 1);
				killBroadcastItemView.gameObject.SetActive(value: true);
				return killBroadcastItemView;
			}
			return CreateNewKillTipsItemView(weaponSkinId, parent);
		}
		return CreateNewKillTipsItemView(weaponSkinId, parent);
	}

	private KillBroadcastItemView CreateNewKillTipsItemView(int weaponSkinId, RectTransform parent)
	{
		KillBroadcastItemView result = null;
		WeaponSkinsHUD tbWeaponSkinsHUD = GetTbWeaponSkinsHUD(weaponSkinId);
		GameObject gameObject = ((tbWeaponSkinsHUD == null || string.IsNullOrEmpty(tbWeaponSkinsHUD.PvpKillNotice)) ? LoadPrefab("BattleKillTipsItem", parent) : LoadPrefab(tbWeaponSkinsHUD.PvpKillNotice, parent));
		if (gameObject != null)
		{
			result = gameObject.GetComponent<KillBroadcastItemView>();
		}
		return result;
	}

	private void RecycleKillTraceData(int index)
	{
		if (index >= 0 && index < _listKillTraceData.Count)
		{
			KillTraceData killTraceData = _listKillTraceData.get_Item(index);
			_listKillTraceData.RemoveAt(index);
			if (_dicKillBroadcastItemViewPool.TryGetValue(killTraceData.weaponSkinId, out var value))
			{
				value.Add(killTraceData.itemView);
			}
			else
			{
				value = CollectionPool<List<KillBroadcastItemView>, KillBroadcastItemView>.Get();
				value.Add(killTraceData.itemView);
				_dicKillBroadcastItemViewPool.set_Item(killTraceData.weaponSkinId, value);
			}
			killTraceData.itemView.gameObject.SetActive(value: false);
			GenericPool<KillTraceData>.Release(killTraceData);
		}
	}

	private void UpdateKillTips(float deltaTime)
	{
		for (int num = _listKillTraceData.Count - 1; num >= 0; num--)
		{
			KillTraceData killTraceData = _listKillTraceData.get_Item(num);
			killTraceData.OnUpdate(deltaTime);
			if (killTraceData.state == 3)
			{
				RecycleKillTraceData(num);
			}
		}
	}
}
