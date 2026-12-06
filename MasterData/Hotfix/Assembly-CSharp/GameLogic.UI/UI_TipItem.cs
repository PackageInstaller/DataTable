using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UI_TipItem : UIBase
{
	private static readonly int PANEL_WIDTH = 456;

	private static readonly int PANEL_HEIGHT = 564;

	private static readonly int PANEL_OFFSET = 280;

	[Header("道具图标")]
	public UI2DSprite uiSprite_icon;

	[Header("道具名称")]
	public UILabel uiLabel_name;

	[Header("道具星级")]
	public GameObject[] arrObj_star = new GameObject[GlobalConfig.ITEM_RARITY_MAX];

	[Header("道具库存")]
	public UILabel uiLabel_count;

	[Header("道具详情")]
	public UILabel uiLabel_desc;

	public UILabel uiLabel_desc2;

	[Header("途径列表")]
	public UICtrl_gotoList uiCtrl_gotoList;

	[Header("指针")]
	public UI2DSprite uiSprite_arrow;

	private Ctrl_Tips _ctrl_tip;

	private Rect _area;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_TipItem_RefreshData>(CallBack_RefreshItemData);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_TipItem_SetTipPos>(CallBack_SetPos);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__TouchBegin>(CallBack_ClosePop);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__CloseTipItem>(CallBack_CloseThis);
		_ctrl_tip = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Tips>();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl_tip.RP_RequestItemData();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_TipItem_RefreshData>(CallBack_RefreshItemData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_TipItem_SetTipPos>(CallBack_SetPos);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__TouchBegin>(CallBack_ClosePop);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__CloseTipItem>(CallBack_CloseThis);
	}

	private void CallBack_RefreshItemData(GameData_Item itemData)
	{
		if (itemData != null)
		{
			if (itemData.itemType == 103)
			{
				uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().SuitIcon.GetSprite(itemData.icon);
			}
			else if (itemData.itemType == 102)
			{
				uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().WeaponIcon.GetSprite(itemData.icon);
			}
			else
			{
				uiSprite_icon.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(itemData.icon);
			}
			uiLabel_name.text = itemData.name;
			uiLabel_desc.text = itemData.intro;
			uiLabel_desc2.text = itemData.desc;
			uiLabel_count.text = Localization.Get("UI_StoreCount") + Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemNumber(itemData.ID);
			for (int i = 0; i < arrObj_star.Length; i++)
			{
				GLMisc.SetActive(arrObj_star[i], i < itemData.rare);
			}
			string[] array = itemData.gotoUI.Split('|');
			if (array != null && array.Length != 0 && !string.IsNullOrEmpty(array[0]))
			{
				uiCtrl_gotoList.RefreshData(array);
			}
		}
	}

	private void CallBack_SetPos(Vector3 rate)
	{
		VecInt2 screenSize = MonoSingleton<UIMgr>.Get().GetScreenSize();
		Vector3 localPosition = uiObj_UIContent.gameObject.transform.localPosition;
		localPosition.x = (rate.x - 0.5f) * (float)screenSize.x;
		localPosition.y = (rate.y - 0.5f) * (float)screenSize.y;
		localPosition.x -= 70f;
		localPosition.y -= 370f;
		Transform transform = uiSprite_arrow.transform;
		Vector3 localPosition2 = transform.localPosition;
		if (localPosition.x > (float)PANEL_OFFSET)
		{
			localPosition2 = new Vector3(localPosition2.x + localPosition.x - (float)PANEL_OFFSET, localPosition2.y);
			transform.localPosition = localPosition2;
			localPosition.x = PANEL_OFFSET;
		}
		else if (localPosition.x < (float)(-PANEL_OFFSET))
		{
			localPosition2 = new Vector3(localPosition2.x + localPosition.x + (float)PANEL_OFFSET, localPosition2.y);
			transform.localPosition = localPosition2;
			localPosition.x = -PANEL_OFFSET;
		}
		if (localPosition.y < -780f)
		{
			transform.localPosition += new Vector3(0f, -714f);
			transform.localEulerAngles = new Vector3(0f, 0f, 180f);
			localPosition.y += 740f;
		}
		uiObj_UIContent.gameObject.transform.localPosition = localPosition;
		_area = new Rect(localPosition.x - (float)(PANEL_WIDTH / 2), localPosition.y - (float)(PANEL_HEIGHT / 2), PANEL_WIDTH, PANEL_HEIGHT);
	}

	private void CallBack_ClosePop(Touch touch)
	{
		_ = _area;
		playClickSound();
		VecInt2 screenSize = MonoSingleton<UIMgr>.Get().GetScreenSize();
		Vector3 zero = Vector3.zero;
		zero.x = touch.position.x - (float)(screenSize.x / 2);
		zero.y = touch.position.y - (float)(screenSize.y / 2);
		if (!_area.Contains(zero))
		{
			closeMe();
		}
	}

	private void CallBack_CloseThis()
	{
		closeMe();
	}

	private void playClickSound()
	{
		if (GetComponent<UISoundEffect>() != null)
		{
			GetComponent<UISoundEffect>().PlaySE();
		}
	}
}
