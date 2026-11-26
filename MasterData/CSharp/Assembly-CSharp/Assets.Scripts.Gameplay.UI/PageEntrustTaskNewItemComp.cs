using Azur.Gameplay;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Assets.Scripts.Gameplay.UI;

public class PageEntrustTaskNewItemComp
{
	public EntrustTaskNewStore store;

	public GameObjectBinderWrapBool m_gbLock;

	public GameObjectBinderWrapBool m_gbComplete;

	public RectTransform reddotNormal;

	public LTextMeshProUGUIBinderWrap<string> m_txtTaskName;

	public GameObjectBinderWrapBool m_gbSelect;

	public PageEntrustTaskNew.ItemInfo Info;

	public LImageBinderWrap<string> m_imgIcon;

	public GameObjectBinderWrapBool m_gbInfo;

	public GameObjectBinderWrapBool m_gbEmpty;

	public LImageBinderWrap<string> m_bg;

	private GameObject m_Item;

	public void Create(GameObject item)
	{
		m_Item = item;
		m_Item.GetComponent<LButton>().onPointerEnter.AddListener(OnHover);
	}

	private void OnHover()
	{
		GameAudioManager.PlaySound("Play_SFX_System_UI_Commission_Glance_L2");
	}

	public void RefreshState()
	{
		m_gbSelect.Value = Info.IsSelect;
	}

	public void Update(PageEntrustTaskNew.ItemInfo info)
	{
		Info = info;
		m_gbLock.Value = false;
		m_gbComplete.Value = false;
		m_gbLock.Value = false;
		m_gbComplete.Value = false;
		m_gbEmpty.Value = false;
		m_gbInfo.Value = false;
		if (info.Data == null)
		{
			m_gbEmpty.Value = true;
			return;
		}
		m_bg.Value = ((info.Data.bg != null) ? info.Data.bg[0] : "");
		m_gbInfo.Value = true;
		m_gbLock.Value = !store.HasUnlock(Info.Data);
		if (!m_gbLock.Value)
		{
			m_gbComplete.Value = store.getIsTrainTaskCompleted((uint)Info.Data.taskid);
		}
		m_txtTaskName.Value = Info.Data.taskName.value;
		m_imgIcon.Value = GetImgPath();
		m_gbSelect.Value = Info.IsSelect;
		reddotNormal.gameObject.SetActive(store.IsNewState(Info.Data));
		RefreshState();
	}

	private string GetImgPath()
	{
		return store.GetTaskType(Info.Data) switch
		{
			EntrustTaskNewStore.TrainTaskType.dungeon => Info.Data.pic1[0], 
			EntrustTaskNewStore.TrainTaskType.hero => Info.Data.pic2[0], 
			EntrustTaskNewStore.TrainTaskType.kiBoDuel => Info.Data.pic3[0], 
			_ => "", 
		};
	}

	public void OnClick()
	{
		if (store.IsNewState(Info.Data))
		{
			reddotNormal.gameObject.SetActive(value: false);
			AzurWorld.RedDotMgr.MarkNew($"EntrustTrain_{Info.Data.taskid}");
		}
	}
}
