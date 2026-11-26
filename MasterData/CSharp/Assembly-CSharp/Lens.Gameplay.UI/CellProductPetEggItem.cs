using System;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Home;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellProductPetEggItem : UIModule
{
	protected const string IMAGE_ICON = "imageIcon";

	protected const string TXT_PET_EGG_NAME = "txtPetEggName";

	protected const string ACTIVE_HATCHING = "activeHatching";

	protected const string ACTIVE_IN_QUEUE = "activeInQueue";

	protected const string ACTIVE_SELECT = "activeSelect";

	protected const string ACTIVE_HATCHED = "activeHatched";

	protected const string ACTIVE_CONTENT = "active_content";

	protected const string ACTIVE_COMPLETE = "activeComplete";

	protected const string ACTIVE_CARD = "activeCard";

	protected const string IMAGE_CARD = "imageCard";

	protected const string ACTIVE_ELE = "active_ele";

	protected const string ON_CLICK = "onClick";

	protected LImageBinderWrap<string> m_imageIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtPetEggName;

	protected GameObjectBinderWrapBool m_activeHatching;

	protected GameObjectBinderWrapBool m_activeInQueue;

	protected GameObjectBinderWrapBool m_activeSelect;

	protected GameObjectBinderWrapBool m_activeHatched;

	protected GameObjectBinderWrapBool m_activeContent;

	protected GameObjectBinderWrapBool m_activeComplete;

	protected GameObjectBinderWrapBool m_activeCard;

	protected LImageBinderWrap<string> m_imageCard;

	protected GameObjectBinderWrapBool m_activeEle;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	private uint m_guid;

	private uint m_buildGuid;

	private int m_refreshTimerId;

	public Action<uint> OnClickSelectId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imageIcon = new LImageBinderWrap<string>("imageIcon", bind);
		m_txtPetEggName = new LTextMeshProUGUIBinderWrap<string>("txtPetEggName", bind);
		m_activeHatching = new GameObjectBinderWrapBool("activeHatching", bind);
		m_activeInQueue = new GameObjectBinderWrapBool("activeInQueue", bind);
		m_activeSelect = new GameObjectBinderWrapBool("activeSelect", bind);
		m_activeHatched = new GameObjectBinderWrapBool("activeHatched", bind);
		m_activeContent = new GameObjectBinderWrapBool("active_content", bind);
		m_activeComplete = new GameObjectBinderWrapBool("activeComplete", bind);
		m_activeCard = new GameObjectBinderWrapBool("activeCard", bind);
		m_imageCard = new LImageBinderWrap<string>("imageCard", bind);
		m_activeEle = new GameObjectBinderWrapBool("active_ele", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnBtnClick;
		m_txtPetEggName.Value = "";
		m_activeHatching.Value = false;
		m_activeInQueue.Value = false;
		m_activeSelect.Value = false;
		m_activeHatched.Value = false;
		m_activeContent.Value = false;
	}

	public override void OnClose()
	{
		StopRefreshTimer();
		base.OnClose();
	}

	private void OnBtnClick()
	{
		if (m_guid != 0)
		{
			OnClickSelectId?.Invoke(m_guid);
		}
	}

	private void OnTimerCallback(float deltaTime)
	{
		RefreshView(m_guid, m_buildGuid);
	}

	private void StopRefreshTimer()
	{
		if (m_refreshTimerId != 0)
		{
			TimerMgr.instance.Stop(m_refreshTimerId);
			m_refreshTimerId = 0;
		}
	}

	public uint GetGuid()
	{
		return m_guid;
	}

	public void SetSelect(bool state)
	{
		m_activeSelect.Value = state;
	}

	public void RefreshView(uint guid, uint buildGuid)
	{
		m_guid = guid;
		m_buildGuid = buildGuid;
		SetPetEggDataContent(guid, buildGuid);
	}

	private void SetPetEggDataContent(uint guid, uint buildGuid)
	{
		StopRefreshTimer();
		if (guid == 0)
		{
			m_activeContent.Value = false;
			return;
		}
		m_activeContent.Value = true;
		PetEggData eggData = StoreManager.GetStore<PetStore>().GetEggData(guid);
		if (eggData == null)
		{
			return;
		}
		ItemManager.ItemConfigData generalPetEggItem = AzurWorld.ItemMgr.getGeneralPetEggItem((int)eggData.configId);
		int eggFirstAffix = StoreManager.GetStore<PetStore>().GetEggFirstAffix(guid);
		m_imageIcon.Value = generalPetEggItem.icon;
		m_txtPetEggName.Value = generalPetEggItem.name;
		m_activeEle.Value = eggFirstAffix != 0;
		uint productGuidBySpecialGuid = StoreManager.GetStore<HomeStore>().ProductModule.GetProductGuidBySpecialGuid(buildGuid, guid);
		HomeBuildProductState productState = StoreManager.GetStore<HomeStore>().ProductModule.GetProductState(buildGuid, productGuidBySpecialGuid);
		if (productState != HomeBuildProductState.NONE)
		{
			m_activeHatching.Value = productState == HomeBuildProductState.RUNNING;
			m_activeInQueue.Value = productState == HomeBuildProductState.WAITNIG;
			m_activeHatched.Value = productState == HomeBuildProductState.FINISH;
			m_activeComplete.Value = productState == HomeBuildProductState.FINISH;
			int itemID = (int)((eggData.cardId == 0) ? StoreManager.GetStore<PetStore>().GetDefaultCatchCardId() : eggData.cardId);
			ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(3, itemID);
			if (itemConfig != null)
			{
				m_activeCard.Value = true;
				m_imageCard.Value = itemConfig.icon;
			}
			m_refreshTimerId = TimerMgr.instance.Repeat(OnTimerCallback, 1f);
		}
		else
		{
			m_activeHatching.Value = false;
			m_activeInQueue.Value = false;
			m_activeHatched.Value = false;
			m_activeComplete.Value = false;
			m_activeCard.Value = false;
		}
	}
}
