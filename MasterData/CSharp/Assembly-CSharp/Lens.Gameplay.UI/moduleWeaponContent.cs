using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public class moduleWeaponContent : UIModule
{
	protected const string ACTIVE_OWNER = "active_owner";

	protected const string MODULE_OWNER = "module_owner";

	protected const string ACTIVE_LOCK = "active_lock";

	protected const string ACTIVE_ELEMENT = "active_element";

	protected const string MODULE_ELEMENT = "module_element";

	protected const string ACTIVE_ACCESSORY_QUALITY = "active_accessoryQuality";

	protected const string MODULE_ACCESSORY_QUALITY = "module_accessoryQuality";

	protected const string ACTIVE_POS = "active_pos";

	protected const string MODULE_POS = "module_pos";

	protected const string ACTIVE_ELEMENT_GROUP = "active_elementGroup";

	protected const string MODULE_ELEMENT_GROUP = "module_elementGroup";

	protected const string ACTIVE_HERO_IMG = "active_heroImg";

	protected GameObjectBinderWrapBool m_activeOwner;

	protected UIBindingBinderWrap<cellOwner> m_moduleOwner;

	protected GameObjectBinderWrapBool m_activeLock;

	protected GameObjectBinderWrapBool m_activeElement;

	protected UIBindingBinderWrap<CellHeroElement> m_moduleElement;

	protected GameObjectBinderWrapBool m_activeAccessoryQuality;

	protected UIBindingBinderWrap<CellAccessoryQuality> m_moduleAccessoryQuality;

	protected GameObjectBinderWrapBool m_activePos;

	protected UIBindingBinderWrap<cellPosition> m_modulePos;

	protected GameObjectBinderWrapBool m_activeElementGroup;

	protected UIBindingBinderWrap<cellElementGroup> m_moduleElementGroup;

	protected GameObjectBinderWrapBool m_activeHeroImg;

	private CellBasicItemParams m_data;

	public override void BindComponent()
	{
		base.BindComponent();
		m_activeOwner = new GameObjectBinderWrapBool("active_owner", bind);
		m_moduleOwner = new UIBindingBinderWrap<cellOwner>("module_owner", bind, this);
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
		m_activeElement = new GameObjectBinderWrapBool("active_element", bind);
		m_moduleElement = new UIBindingBinderWrap<CellHeroElement>("module_element", bind, this);
		m_activeAccessoryQuality = new GameObjectBinderWrapBool("active_accessoryQuality", bind);
		m_moduleAccessoryQuality = new UIBindingBinderWrap<CellAccessoryQuality>("module_accessoryQuality", bind, this);
		m_activePos = new GameObjectBinderWrapBool("active_pos", bind);
		m_modulePos = new UIBindingBinderWrap<cellPosition>("module_pos", bind, this);
		m_activeElementGroup = new GameObjectBinderWrapBool("active_elementGroup", bind);
		m_moduleElementGroup = new UIBindingBinderWrap<cellElementGroup>("module_elementGroup", bind, this);
		m_activeHeroImg = new GameObjectBinderWrapBool("active_heroImg", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleOwner.Dispose();
		m_moduleElement.Dispose();
		m_moduleAccessoryQuality.Dispose();
		m_modulePos.Dispose();
		m_moduleElementGroup.Dispose();
	}

	public override void Created()
	{
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public void RefreshUI(CellBasicItemParams data)
	{
		m_data = data;
		if (data.itemType == 9)
		{
			refreshSoulEssence(data);
		}
		else if (data.itemType == 15)
		{
			refreshAccessory(data);
		}
		else if (data.itemType == 33)
		{
			m_activeElement.Value = true;
			refreshCustomAccessory(data);
		}
		else if (data.itemType == 1)
		{
			refreshHero(data);
		}
	}

	private void refreshSoulEssence(CellBasicItemParams data)
	{
		m_activeElement.Value = false;
		m_activeElementGroup.Value = false;
		m_activeHeroImg.Value = false;
		int validProfession = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(data.itemId).validProfession;
		ulong num = 0uL;
		m_activeAccessoryQuality.Value = false;
		if (data.guid == 0L)
		{
			m_activeLock.Value = false;
		}
		else
		{
			SoulEssenceManager.SoulessenceItem soulessenceItem = AzurWorld.SoulEssenceMgr.getsoulessenceItem((int)data.guid);
			m_activeLock.Value = soulessenceItem.bLock;
			num = soulessenceItem.wearHero;
		}
		if (validProfession != 0)
		{
			ulong heroGuid = num;
			if (data.isCompareHeroPos)
			{
				heroGuid = data.compareHeroGuid;
			}
			m_activePos.Value = true;
			m_modulePos.Value.Refresh(validProfession, heroGuid);
		}
		else
		{
			m_activePos.Value = false;
		}
		if (num != 0L)
		{
			m_activeOwner.Value = true;
			m_moduleOwner.Value.Refresh(m_data.itemType, num);
		}
		else
		{
			m_activeOwner.Value = false;
		}
	}

	private void refreshAccessory(CellBasicItemParams data)
	{
		m_activeElementGroup.Value = false;
		m_activeHeroImg.Value = false;
		TDAccessory data2 = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(data.itemId);
		if (data2 == null)
		{
			m_activeElement.Value = false;
			m_activeLock.Value = false;
			m_activeAccessoryQuality.Value = false;
			m_activeOwner.Value = false;
			m_activePos.Value = false;
			return;
		}
		int position = data2.position;
		ulong num = 0uL;
		int elementAttr = data2.elementAttr;
		if (elementAttr != 0)
		{
			m_activeElement.Value = true;
			_ = AzurWorld.AccessoryMgr.getAccessory((int)data.guid)?.level;
			int battleInfoByGroupId = TDAccessoryMainTable.GetBattleInfoByGroupId(elementAttr);
			m_moduleElement.Value.SetData(TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(battleInfoByGroupId).elementType));
		}
		else
		{
			m_activeElement.Value = false;
		}
		if (data.guid == 0L)
		{
			m_activeLock.Value = false;
			m_activeAccessoryQuality.Value = false;
			m_activeOwner.Value = false;
		}
		else
		{
			AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory((int)data.guid);
			if (accessory == null)
			{
				m_activeLock.Value = false;
				m_activeAccessoryQuality.Value = false;
				m_activeOwner.Value = false;
			}
			else
			{
				m_activeLock.Value = accessory.bLock;
				if (accessory.quality != 0)
				{
					m_activeAccessoryQuality.Value = true;
					m_moduleAccessoryQuality.Value.Refresh((int)accessory.quality);
				}
				else
				{
					m_activeAccessoryQuality.Value = false;
				}
				num = accessory.wearHero;
				if (num != 0L)
				{
					m_activeOwner.Value = true;
					m_moduleOwner.Value.Refresh(m_data.itemType, num);
				}
				else
				{
					m_activeOwner.Value = false;
				}
			}
		}
		if (position != 0)
		{
			ulong heroGuid = num;
			if (data.isCompareHeroPos)
			{
				heroGuid = data.compareHeroGuid;
			}
			m_activePos.Value = true;
			m_modulePos.Value.Refresh(position, heroGuid);
		}
		else
		{
			m_activePos.Value = false;
		}
	}

	private void refreshCustomAccessory(CellBasicItemParams data)
	{
		m_activeElementGroup.Value = false;
		m_activeHeroImg.Value = false;
		TDAccessory data2 = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(TDBaseTable<TDAccessoryCustomedTable, TDAccessoryCustomed, int>.GetData(data.itemId).accessoryId);
		if (data2 == null)
		{
			m_activeElement.Value = false;
			m_activeLock.Value = false;
			m_activeAccessoryQuality.Value = false;
			m_activeOwner.Value = false;
			m_activePos.Value = false;
			return;
		}
		int position = data2.position;
		ulong heroGuid = 0uL;
		int elementAttr = data2.elementAttr;
		if (elementAttr != 0)
		{
			m_activeElement.Value = true;
			int battleInfoByGroupId = TDAccessoryMainTable.GetBattleInfoByGroupId(elementAttr);
			m_moduleElement.Value.SetData(TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(TDBaseTable<TDBattleInfoTable, TDBattleInfo, int>.GetData(battleInfoByGroupId).elementType));
		}
		else
		{
			m_activeElement.Value = false;
		}
		m_activeLock.Value = false;
		m_activeAccessoryQuality.Value = false;
		m_activeOwner.Value = false;
		if (position != 0)
		{
			if (data.isCompareHeroPos)
			{
				_ = data.compareHeroGuid;
			}
			m_activePos.Value = true;
			m_modulePos.Value.Refresh(position, heroGuid);
		}
		else
		{
			m_activePos.Value = false;
		}
	}

	private void refreshHero(CellBasicItemParams data)
	{
		m_activeLock.Value = false;
		m_activeAccessoryQuality.Value = false;
		m_activeElement.Value = false;
		m_activePos.Value = false;
		m_activeHeroImg.Value = true;
		m_modulePos.Value.Refresh(0, 0uL);
		m_activeElementGroup.Value = true;
		m_moduleElementGroup.Value.Refresh(data.itemId, 2);
		ulong num = 0uL;
		if (data.guid != 0L)
		{
			num = AzurWorld.heroMgr.GetHero(data.guid).petId;
		}
		if (num != 0L)
		{
			m_activeOwner.Value = true;
			m_moduleOwner.Value.Refresh(m_data.itemType, num);
		}
		else
		{
			m_activeOwner.Value = false;
		}
	}

	public void refreshLock(bool bLock)
	{
		m_activeLock.Value = bLock;
	}

	public void RefreshOwner(ulong guid)
	{
		_ = m_data;
	}
}
