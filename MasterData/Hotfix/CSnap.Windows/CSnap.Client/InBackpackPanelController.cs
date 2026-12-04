using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.UIFramework;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using cfg;
using cfg.common;

namespace CSnap.Client;

public class InBackpackPanelController : APanelController
{
	private MonoInBackpackPanelController monoData;

	private TbPassiveSkillGroup _tbPassiveSkillGroup;

	private World currentWorld;

	private List<int> BDList = new List<int>();

	private string path2 = "Assets/GameRes/UI/Common/Atlas/BD/";

	private static PoolService _poolService;

	private List<GameObject> itemList = new List<GameObject>();

	private IMessageSystem messageService;

	private bool randomOnce;

	protected override void OnOpen()
	{
		currentWorld = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (_poolService == null)
		{
			_poolService = currentWorld.GetService<IService>("NewPoolService") as PoolService;
		}
		Tables tables = currentWorld.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		if (_tbPassiveSkillGroup == null)
		{
			_tbPassiveSkillGroup = tables.TbPassiveSkillGroup;
		}
		if (itemList.Count == 0)
		{
			for (int i = 0; i < 2; i++)
			{
				GameObject gameObject = _poolService.GetDefault().Spawn("CardGroupItem", monoData.contentLayout).GetGameObject();
				Transform transform = gameObject.transform;
				transform.localScale = Vector3.one;
				transform.localPosition = Vector3.zero;
				CardGroupItemView component = gameObject.GetComponent<CardGroupItemView>();
				component.Init();
				component.monoData.btnmain.transform.GetChild(3).GetComponent<RaycastFilter>().raycastTarget = false;
				itemList.Add(gameObject);
			}
		}
		messageService = MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IMessageSystem>("MessageService");
		messageService?.AddListenerCB<int>(20000u, AddPassiveSkill);
		monoData.btnBackpackGray.gameObject.SetActive(value: false);
		randomOnce = false;
		AddUpdate();
	}

	protected override void OnClose()
	{
		messageService?.RemoveListenerCB<int>(20000u, AddPassiveSkill);
		RemoveUpdate();
		if (_poolService != null)
		{
			foreach (GameObject item in itemList)
			{
				_poolService.GetDefault().Release(item);
			}
			itemList.Clear();
		}
		BDList.Clear();
	}

	public void Init()
	{
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoInBackpackPanelController>();
		}
	}

	protected override void OnUpdate()
	{
		Entity entity = PawnUtil.LocalPlayerEntity(MonoSingleton<UIViewManager>.Instance.GetWorld());
		if (entity != null)
		{
			PlayerOldBDDataRepComponent component = entity.GetComponent<PlayerOldBDDataRepComponent>();
			if (component != null && BDList.ListNotEqual(component.BDList))
			{
				BDList.Clear();
				BDList.AddRange(component.BDList);
				DrawPanel();
			}
		}
	}

	private void DrawPanel()
	{
		if (BDList.Count <= 0 || itemList.Count <= 0)
		{
			return;
		}
		Entity entity = PawnUtil.LocalRoleEntity(MonoSingleton<UIViewManager>.Instance.GetWorld());
		if (entity != null)
		{
			if (!randomOnce)
			{
				MonoSingleton<UIViewManager>.Instance.ShowBroadCast(390);
			}
			else
			{
				randomOnce = false;
			}
			PassiveSkillGroup passiveSkillGroup = _tbPassiveSkillGroup[BDList.get_Item(0)];
			CardGroupItemView component = itemList.get_Item(0).GetComponent<CardGroupItemView>();
			CloseCardItemSomeComponent(component);
			UIUtils.SetImageAsync(passiveSkillGroup.SkillGroupIconID, component.monoData.imgcardicon);
			uint playerRoleId = entity.GetComponent<RoleAvatarInfoComponent>().m_PlayerRoleId;
			string value;
			if (passiveSkillGroup.SkillGroupName.Keys.Contains((int)playerRoleId))
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)passiveSkillGroup.SkillGroupName.get_Item((int)playerRoleId), out value);
			}
			else
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)passiveSkillGroup.SkillGroupName.get_Item(0), out value);
			}
			component.monoData.txtBDName.SetText(value);
			string value2;
			if (passiveSkillGroup.SkillGroupDescribe.Keys.Contains((int)playerRoleId))
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)passiveSkillGroup.SkillGroupDescribe.get_Item((int)playerRoleId), out value2);
			}
			else
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)passiveSkillGroup.SkillGroupDescribe.get_Item(0), out value2);
			}
			component.monoData.txtdescribe.SetText(value2);
			component.monoData.txtstate.SetText(62uL);
			component.monoData.btnmain.onClick.RemoveAllListeners();
			component.monoData.btnmain.onClick.AddListener(() =>
			{
				AddPassiveSkill(0);
			});
			PassiveSkillGroup passiveSkillGroup2 = _tbPassiveSkillGroup[BDList.get_Item(1)];
			CardGroupItemView component2 = itemList.get_Item(1).GetComponent<CardGroupItemView>();
			CloseCardItemSomeComponent(component2);
			UIUtils.SetImageAsync(passiveSkillGroup2.SkillGroupIconID, component2.monoData.imgcardicon);
			if (passiveSkillGroup2.SkillGroupName.Keys.Contains((int)playerRoleId))
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)passiveSkillGroup2.SkillGroupName.get_Item((int)playerRoleId), out value);
			}
			else
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)passiveSkillGroup2.SkillGroupName.get_Item(0), out value);
			}
			component2.monoData.txtBDName.SetText(value);
			if (passiveSkillGroup2.SkillGroupDescribe.Keys.Contains((int)playerRoleId))
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)passiveSkillGroup2.SkillGroupDescribe.get_Item((int)playerRoleId), out value2);
			}
			else
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)passiveSkillGroup2.SkillGroupDescribe.get_Item(0), out value2);
			}
			component2.monoData.txtdescribe.SetText(value2);
			component2.monoData.txtstate.SetText(62uL);
			component2.monoData.btnmain.onClick.RemoveAllListeners();
			component2.monoData.btnmain.onClick.AddListener(() =>
			{
				AddPassiveSkill(1);
			});
		}
	}

	private void CloseCardItemSomeComponent(CardGroupItemView itemView)
	{
		itemView.monoData.imgqualitylight.gameObject.SetActive(value: false);
		itemView.monoData.maskquality.gameObject.SetActive(value: false);
		itemView.monoData.imglockbg.gameObject.SetActive(value: false);
		itemView.monoData.imglight.gameObject.SetActive(value: false);
	}

	public void AddPassiveSkill(int index)
	{
		Signals.Get<GetBDFinsihSingal>().Dispatch();
		Entity entity = PawnUtil.LocalPlayerEntity(MonoSingleton<UIViewManager>.Instance.GetWorld());
		if (entity == null)
		{
			return;
		}
		Entity entity2 = PawnUtil.LocalRoleEntity(currentWorld);
		if (entity2 != null)
		{
			World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
			if (ReliableMsgManager.Alloc(ReliableEventIndex<SelectBDReliableMsg>.Index) is SelectBDReliableMsg selectBDReliableMsg)
			{
				selectBDReliableMsg.RequestFrame = world.CommandFrame;
				selectBDReliableMsg.BdIndex = index;
				selectBDReliableMsg.SkillID = BDList.get_Item(index);
				selectBDReliableMsg.playerEntityId = entity.ID;
				selectBDReliableMsg.roleEntityId = entity2.ID;
				ReliableEventUtil.ClientSendReliableEvent(world, selectBDReliableMsg);
			}
		}
	}

	private void ChangeCharacterNotify(uint oldEntityID, uint newEntityID)
	{
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoInBackpackPanelController>();
		}
	}
}
