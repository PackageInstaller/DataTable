using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class HomeCharHudUIController : UIControllerBase
{
	public List<HomeCharHudItemUIController> m_chrHudPopMsgList = new List<HomeCharHudItemUIController>();

	public float m_refreshPopMsgTimer;

	public HomeMainUITask m_belongTask;

	[AutoBind("./ChatPopMsg", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_chatPopMsg;

	public void Init()
	{
		DeactiveList();
		Dictionary<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> dictionary = GameStaticVar.gamePlayer._0024LVD().ToDictionary((KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> keyValuePair) => keyValuePair.Key, (KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> keyValuePair) => keyValuePair.Value);
		int num = 0;
		foreach (KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo> item in dictionary)
		{
			if (item.Value.CustomizeObjectType == HomeSceneCustsomizeObjectType.HomeSceneCustsomizeObjectType_Animal)
			{
				continue;
			}
			HomeCharActor homeCharActor = m_belongTask.HomeSceneController.GetActorByPos(item.Key) as HomeCharActor;
			if (!(homeCharActor == null))
			{
				HomeCharHudItemUIController itemCtrl = GetItemCtrl(num);
				if (homeCharActor != null)
				{
					itemCtrl.Init(homeCharActor, m_belongTask);
				}
				num++;
			}
		}
	}

	public void OnInteractionChar(int _1)
	{
		if (_1 == 0)
		{
			return;
		}
		foreach (HomeCharHudItemUIController chrHudPopMsg in m_chrHudPopMsgList)
		{
			if (chrHudPopMsg.CharId == _1)
			{
				chrHudPopMsg.ShowClickMsg();
			}
		}
	}

	public void SetBelongTask(HomeMainUITask _1)
	{
		m_belongTask = _1;
	}

	public void Tick(float _1)
	{
		int count = m_chrHudPopMsgList.Count;
		if (count == 0)
		{
			return;
		}
		m_refreshPopMsgTimer += Time.deltaTime;
		if (m_refreshPopMsgTimer > 18f)
		{
			int index = Time.frameCount % count;
			HomeCharHudItemUIController homeCharHudItemUIController = m_chrHudPopMsgList.get_Item(index);
			foreach (HomeCharHudItemUIController chrHudPopMsg in m_chrHudPopMsgList)
			{
				if (chrHudPopMsg == homeCharHudItemUIController)
				{
					chrHudPopMsg.ShowDefRandomPopMsg();
				}
				else
				{
					chrHudPopMsg.HidePopMsg();
				}
			}
			m_refreshPopMsgTimer = Time.frameCount % 5;
		}
		foreach (HomeCharHudItemUIController chrHudPopMsg2 in m_chrHudPopMsgList)
		{
			chrHudPopMsg2.Tick(_1);
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public HomeCharHudItemUIController GetItemCtrl(int _1)
	{
		if (_1 < m_chrHudPopMsgList.Count)
		{
			return m_chrHudPopMsgList.get_Item(_1);
		}
		HomeCharHudItemUIController homeCharHudItemUIController = CreateItem();
		m_chrHudPopMsgList.Add(homeCharHudItemUIController);
		return homeCharHudItemUIController;
	}

	public void DeactiveList()
	{
		foreach (HomeCharHudItemUIController chrHudPopMsg in m_chrHudPopMsgList)
		{
			chrHudPopMsg.SetActiveSafely(_1: false);
			chrHudPopMsg.Init(null, null);
		}
	}

	private HomeCharHudItemUIController CreateItem()
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_chatPopMsg.gameObject);
		if (gameObject != null)
		{
			gameObject.SetActiveSafely(_1: true);
			HomeCharHudItemUIController homeCharHudItemUIController = GameObjectUtility.AddControllerToGameObject<HomeCharHudItemUIController>(gameObject);
			if (homeCharHudItemUIController != null)
			{
				gameObject.transform.SetParent(base.gameObject.transform, worldPositionStays: false);
				return homeCharHudItemUIController;
			}
		}
		return null;
	}
}
