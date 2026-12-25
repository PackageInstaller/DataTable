using System;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SpecificMaterialListUIController : UIControllerBase
{
	public Action ActionOnClose;

	private GameObjectPool<MaterialItemUIController> m_specificItemPool = new GameObjectPool<MaterialItemUIController>();

	private const int m_yun = 400000004;

	private const int m_yunshi = 400000003;

	public const int m_qirenshi = 402022001;

	private const int m_huansuipo = 402024901;

	private const int m_michuanshike = 402024902;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./BGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Root/Content/Item1", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_itemProto;

	[AutoBind("./Root/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./Root/Content/BGImage/LineImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_listTitle;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_specificItemPool.Setup(m_itemProto, m_itemRoot);
		m_backBtn.AddClickListener(() =>
		{
			if (ActionOnClose != null)
			{
				ActionOnClose();
			}
		});
	}

	public void ShowYunShiUI(int p1)
	{
		m_specificItemPool.Deactive();
		byte b = 0;
		int num = InnerFakeStaticActorHelper.GetStaticActor(p1)?._0024And() ?? 0;
		if (num > 0)
		{
			b ^= 1;
		}
		m_specificItemPool.Allocate().FillInfo(400000004, num, p3: true, b == 1);
		if (SpecificMaterialUtility.NeedShowExclusiveMaterialItem(p1))
		{
			int num2 = 0;
			int p2 = 400000003;
			ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(p1);
			if (configDataCharacterExclusiveMaterialInfo != null)
			{
				num2 = configDataCharacterExclusiveMaterialInfo.InnerPowerMaterialId.Sum((int p3) => GameStaticVar.gamePlayer._0024Sud(p3, ItemType.ItemType_Material));
				if (num2 > 0)
				{
					b ^= 2;
				}
				int num3 = configDataCharacterExclusiveMaterialInfo.InnerPowerMaterialId.FirstOrDefault();
				if (num3 > 0)
				{
					p2 = num3;
				}
			}
			m_specificItemPool.Allocate().FillInfo(p2, num2, p3: true, b == 2, p5: true);
		}
		int num4 = GameStaticVar.gamePlayer._0024NiD<BagItem>(ItemFunType.ItemFunType_InnerPowerPoint).Sum((BagItem bagItem) => bagItem.m_count);
		if (num4 > 0)
		{
			b ^= 4;
		}
		m_specificItemPool.Allocate().FillInfo(400000003, num4, p3: true, b == 4);
		m_listTitle.SetTextSafely(UIUtility.GetItemName(400000004, ItemType.ItemType_Item));
		m_mainState.SetToUIStateExtra("Show");
	}

	public void ShowQiRenShi(int p1)
	{
		m_specificItemPool.Deactive();
		byte b = 0;
		int num = 0;
		if (SpecificMaterialUtility.NeedShowExclusiveMaterialItem(p1))
		{
			int p2 = 402022001;
			ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(p1);
			if (configDataCharacterExclusiveMaterialInfo != null)
			{
				num = configDataCharacterExclusiveMaterialInfo.DivineWeaponMaterialId.Sum((int p3) => GameStaticVar.gamePlayer._0024Sud(p3, ItemType.ItemType_Material));
				if (num > 0)
				{
					b ^= 2;
				}
				int num2 = configDataCharacterExclusiveMaterialInfo.DivineWeaponMaterialId.FirstOrDefault();
				if (num2 > 0)
				{
					p2 = num2;
				}
			}
			m_specificItemPool.Allocate().FillInfo(p2, num, p3: true, b == 2, p5: true);
		}
		num = GameStaticVar.gamePlayer._0024Sud(402022001, ItemType.ItemType_Material);
		if (num > 0)
		{
			b ^= 4;
		}
		m_specificItemPool.Allocate().FillInfo(402022001, num, p3: true, b == 4);
		m_listTitle.SetTextSafely(UIUtility.GetItemName(402022001, ItemType.ItemType_Material));
		m_mainState.SetToUIStateExtra("Show");
	}

	public void ShowHuanSuiPo(int p1)
	{
		m_specificItemPool.Deactive();
		byte b = 0;
		int num = 0;
		if (SpecificMaterialUtility.NeedShowExclusiveMaterialItem(p1))
		{
			int p2 = 402024901;
			ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(p1);
			if (configDataCharacterExclusiveMaterialInfo != null)
			{
				num = configDataCharacterExclusiveMaterialInfo.InnerForceMaterialId.Sum((int p3) => GameStaticVar.gamePlayer._0024Sud(p3, ItemType.ItemType_Material));
				if (num > 0)
				{
					b ^= 2;
				}
				int num2 = configDataCharacterExclusiveMaterialInfo.InnerForceMaterialId.FirstOrDefault();
				if (num2 > 0)
				{
					p2 = num2;
				}
			}
			m_specificItemPool.Allocate().FillInfo(p2, num, p3: true, b == 2, p5: true);
		}
		num = GameStaticVar.gamePlayer._0024Sud(402024901, ItemType.ItemType_Material);
		if (num > 0)
		{
			b ^= 4;
		}
		m_specificItemPool.Allocate().FillInfo(402024901, num, p3: true, b == 4);
		m_listTitle.SetTextSafely(UIUtility.GetItemName(402024901, ItemType.ItemType_Material));
		m_mainState.SetToUIStateExtra("Show");
	}

	public void ShowMiChuanShiKe(int p1)
	{
		m_specificItemPool.Deactive();
		byte b = 0;
		int num = 0;
		if (SpecificMaterialUtility.NeedShowExclusiveMaterialItem(p1))
		{
			int p2 = 402024902;
			ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(p1);
			if (configDataCharacterExclusiveMaterialInfo != null)
			{
				num = configDataCharacterExclusiveMaterialInfo.ArcaneSkillMaterialId.Sum((int p3) => GameStaticVar.gamePlayer._0024Sud(p3, ItemType.ItemType_Material));
				if (num > 0)
				{
					b ^= 2;
				}
				int num2 = configDataCharacterExclusiveMaterialInfo.ArcaneSkillMaterialId.FirstOrDefault();
				if (num2 > 0)
				{
					p2 = num2;
				}
			}
			m_specificItemPool.Allocate().FillInfo(p2, num, p3: true, b == 2, p5: true);
		}
		num = GameStaticVar.gamePlayer._0024Sud(402024902, ItemType.ItemType_Material);
		if (num > 0)
		{
			b ^= 4;
		}
		m_specificItemPool.Allocate().FillInfo(402024902, num, p3: true, b == 4);
		m_listTitle.SetTextSafely(UIUtility.GetItemName(402024902, ItemType.ItemType_Material));
		m_mainState.SetToUIStateExtra("Show");
	}

	public void CloseUI(Action p1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (flag && p1 != null)
			{
				p1();
			}
		});
	}

	private MaterialItemUIController CloneItem(GameObject p1, Transform p2)
	{
		return GameObjectUtility.AddControllerToGameObject<MaterialItemUIController>(GameObjectUtility.CloneGameObject(p1, p2));
	}
}
