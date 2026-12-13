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

	public void ShowYunShiUI(int _1)
	{
		m_specificItemPool.Deactive();
		byte b = 0;
		int num = InnerFakeStaticActorHelper.GetStaticActor(_1)?._0024YLd() ?? 0;
		if (num > 0)
		{
			b ^= 1;
		}
		m_specificItemPool.Allocate().FillInfo(400000004, num, _1: true, b == 1);
		if (SpecificMaterialUtility.NeedShowExclusiveMaterialItem(_1))
		{
			int num2 = 0;
			int num3 = 400000003;
			ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(_1);
			if (configDataCharacterExclusiveMaterialInfo != null)
			{
				num2 = configDataCharacterExclusiveMaterialInfo.InnerPowerMaterialId.Sum((int num6) => GameStaticVar.gamePlayer._0024Qtd(num6, ItemType.ItemType_Material));
				if (num2 > 0)
				{
					b ^= 2;
				}
				int num4 = configDataCharacterExclusiveMaterialInfo.InnerPowerMaterialId.FirstOrDefault();
				if (num4 > 0)
				{
					num3 = num4;
				}
			}
			m_specificItemPool.Allocate().FillInfo(num3, num2, _1: true, b == 2, _1: true);
		}
		int num5 = GameStaticVar.gamePlayer._0024LhD<BagItem>(ItemFunType.ItemFunType_InnerPowerPoint).Sum((BagItem bagItem) => bagItem.m_count);
		if (num5 > 0)
		{
			b ^= 4;
		}
		m_specificItemPool.Allocate().FillInfo(400000003, num5, _1: true, b == 4);
		m_listTitle.SetTextSafely(UIUtility.GetItemName(400000004, ItemType.ItemType_Item));
		m_mainState.SetToUIStateExtra("Show");
	}

	public void ShowQiRenShi(int _1)
	{
		m_specificItemPool.Deactive();
		byte b = 0;
		int num = 0;
		if (SpecificMaterialUtility.NeedShowExclusiveMaterialItem(_1))
		{
			int num2 = 402022001;
			ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(_1);
			if (configDataCharacterExclusiveMaterialInfo != null)
			{
				num = configDataCharacterExclusiveMaterialInfo.DivineWeaponMaterialId.Sum((int num4) => GameStaticVar.gamePlayer._0024Qtd(num4, ItemType.ItemType_Material));
				if (num > 0)
				{
					b ^= 2;
				}
				int num3 = configDataCharacterExclusiveMaterialInfo.DivineWeaponMaterialId.FirstOrDefault();
				if (num3 > 0)
				{
					num2 = num3;
				}
			}
			m_specificItemPool.Allocate().FillInfo(num2, num, _1: true, b == 2, _1: true);
		}
		num = GameStaticVar.gamePlayer._0024Qtd(402022001, ItemType.ItemType_Material);
		if (num > 0)
		{
			b ^= 4;
		}
		m_specificItemPool.Allocate().FillInfo(402022001, num, _1: true, b == 4);
		m_listTitle.SetTextSafely(UIUtility.GetItemName(402022001, ItemType.ItemType_Material));
		m_mainState.SetToUIStateExtra("Show");
	}

	public void ShowHuanSuiPo(int _1)
	{
		m_specificItemPool.Deactive();
		byte b = 0;
		int num = 0;
		if (SpecificMaterialUtility.NeedShowExclusiveMaterialItem(_1))
		{
			int num2 = 402024901;
			ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(_1);
			if (configDataCharacterExclusiveMaterialInfo != null)
			{
				num = configDataCharacterExclusiveMaterialInfo.InnerForceMaterialId.Sum((int num4) => GameStaticVar.gamePlayer._0024Qtd(num4, ItemType.ItemType_Material));
				if (num > 0)
				{
					b ^= 2;
				}
				int num3 = configDataCharacterExclusiveMaterialInfo.InnerForceMaterialId.FirstOrDefault();
				if (num3 > 0)
				{
					num2 = num3;
				}
			}
			m_specificItemPool.Allocate().FillInfo(num2, num, _1: true, b == 2, _1: true);
		}
		num = GameStaticVar.gamePlayer._0024Qtd(402024901, ItemType.ItemType_Material);
		if (num > 0)
		{
			b ^= 4;
		}
		m_specificItemPool.Allocate().FillInfo(402024901, num, _1: true, b == 4);
		m_listTitle.SetTextSafely(UIUtility.GetItemName(402024901, ItemType.ItemType_Material));
		m_mainState.SetToUIStateExtra("Show");
	}

	public void ShowMiChuanShiKe(int _1)
	{
		m_specificItemPool.Deactive();
		byte b = 0;
		int num = 0;
		if (SpecificMaterialUtility.NeedShowExclusiveMaterialItem(_1))
		{
			int num2 = 402024902;
			ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(_1);
			if (configDataCharacterExclusiveMaterialInfo != null)
			{
				num = configDataCharacterExclusiveMaterialInfo.ArcaneSkillMaterialId.Sum((int num4) => GameStaticVar.gamePlayer._0024Qtd(num4, ItemType.ItemType_Material));
				if (num > 0)
				{
					b ^= 2;
				}
				int num3 = configDataCharacterExclusiveMaterialInfo.ArcaneSkillMaterialId.FirstOrDefault();
				if (num3 > 0)
				{
					num2 = num3;
				}
			}
			m_specificItemPool.Allocate().FillInfo(num2, num, _1: true, b == 2, _1: true);
		}
		num = GameStaticVar.gamePlayer._0024Qtd(402024902, ItemType.ItemType_Material);
		if (num > 0)
		{
			b ^= 4;
		}
		m_specificItemPool.Allocate().FillInfo(402024902, num, _1: true, b == 4);
		m_listTitle.SetTextSafely(UIUtility.GetItemName(402024902, ItemType.ItemType_Material));
		m_mainState.SetToUIStateExtra("Show");
	}

	public void CloseUI(Action _1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
			}
		});
	}

	private MaterialItemUIController CloneItem(GameObject _1, Transform _1)
	{
		return GameObjectUtility.AddControllerToGameObject<MaterialItemUIController>(GameObjectUtility.CloneGameObject(_1, _1));
	}
}
