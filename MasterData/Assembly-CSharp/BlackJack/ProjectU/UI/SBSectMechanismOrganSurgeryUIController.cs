using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectMechanismOrganSurgeryUIController : UIControllerBase
{
	private GameObjectPool<SBSectMechanismOrganSurgeryCategoryUIController> m_pool = new GameObjectPool<SBSectMechanismOrganSurgeryCategoryUIController>();

	[AutoBind("./ListGroup/BookScrollView/ViewPort/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_organSurgeryCategoryRoot;

	[AutoBind("./ListGroup/BookScrollView/ViewPort/Content/MysteriousBookGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_organSurgeryCategoryObj;

	[AutoBind("./ListGroup/BookScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollRect;

	public event Action<int> EventOnOrganSurgeryItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_organSurgeryCategoryObj != null)
		{
			GameObjectUtility.AddControllerToGameObject<SBSectMechanismOrganSurgeryCategoryUIController>(m_organSurgeryCategoryObj);
		}
		m_pool.Setup(m_organSurgeryCategoryObj, m_organSurgeryCategoryRoot);
		m_organSurgeryCategoryObj.SetActiveSafely(_1: false);
	}

	public void UpdatePanel(Dictionary<int, List<int>> _1)
	{
		m_pool.Deactive();
		List<int> list = new List<int>(_1.Keys);
		list.Sort((int num, int num2) =>
		{
			ConfigDataSelfBuildSectOrganSurgeryCategoryInfo configDataSelfBuildSectOrganSurgeryCategoryInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryCategoryInfo(num);
			ConfigDataSelfBuildSectOrganSurgeryCategoryInfo configDataSelfBuildSectOrganSurgeryCategoryInfo2 = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryCategoryInfo(num2);
			return configDataSelfBuildSectOrganSurgeryCategoryInfo.Sort - configDataSelfBuildSectOrganSurgeryCategoryInfo2.Sort;
		});
		foreach (int item in list)
		{
			SBSectMechanismOrganSurgeryCategoryUIController sBSectMechanismOrganSurgeryCategoryUIController = m_pool.Allocate(out var _2);
			if (_2)
			{
				sBSectMechanismOrganSurgeryCategoryUIController.Init();
				sBSectMechanismOrganSurgeryCategoryUIController.EventOnOrganSurgeryItemClick += OnOrganSurgeryItemButtonClick;
			}
			sBSectMechanismOrganSurgeryCategoryUIController.UpdateItem(item, _1.get_Item(item));
		}
	}

	private void OnOrganSurgeryItemButtonClick(int _1)
	{
		if (EventOnOrganSurgeryItemClick != null)
		{
			EventOnOrganSurgeryItemClick(_1);
		}
	}
}
