using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectMechanismOrganSurgeryCategoryUIController : UIControllerBase
{
	private GameObjectPool<SBSectMechanismOrganSurgeryItemUIController> m_pool = new GameObjectPool<SBSectMechanismOrganSurgeryItemUIController>();

	private GameObjectPoolIns m_framePool = new GameObjectPoolIns();

	[AutoBind("./TitleGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_organSurgeryItemRoot;

	[AutoBind("./BookItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_organSurgeryItemObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public GridLayoutGroup m_layout;

	[AutoBind("./FrameGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_frameRoot;

	[AutoBind("./FrameGroup/FrameItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_frameObj;

	public event Action<int> EventOnOrganSurgeryItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_organSurgeryItemObj != null)
		{
			GameObjectUtility.AddControllerToGameObject<SBSectMechanismOrganSurgeryItemUIController>(m_organSurgeryItemObj);
		}
	}

	public void Init()
	{
		m_pool.Setup(m_organSurgeryItemObj, m_organSurgeryItemRoot);
		m_organSurgeryItemObj.SetActiveSafely(p2: false);
		m_framePool.Setup(m_frameObj, m_frameRoot);
		m_frameObj.SetActiveSafely(p2: false);
	}

	public void UpdateItem(int p1, List<int> p2)
	{
		m_pool.Deactive();
		foreach (int item in p2)
		{
			SBSectMechanismOrganSurgeryItemUIController sBSectMechanismOrganSurgeryItemUIController = m_pool.Allocate(out var p3);
			if (p3)
			{
				sBSectMechanismOrganSurgeryItemUIController.Init();
				sBSectMechanismOrganSurgeryItemUIController.EventOnClick += OnOrganSurgeryItemButtonClick;
			}
			sBSectMechanismOrganSurgeryItemUIController.UpdateItem(item);
		}
		ConfigDataSelfBuildSectOrganSurgeryCategoryInfo configDataSelfBuildSectOrganSurgeryCategoryInfo = ConfigDataLoader.Instance.GetConfigDataSelfBuildSectOrganSurgeryCategoryInfo(p1);
		m_nameText.text = ConfigDataUtils._0024Shb(configDataSelfBuildSectOrganSurgeryCategoryInfo.NameStrKey);
		int num = p2.Count / m_layout.constraintCount;
		if (p2.Count % m_layout.constraintCount != 0)
		{
			num++;
		}
		m_framePool.Deactive();
		for (int i = 0; i < num; i++)
		{
			m_framePool.Allocate(out var _);
		}
	}

	private void OnOrganSurgeryItemButtonClick(int p1)
	{
		if (EventOnOrganSurgeryItemClick != null)
		{
			EventOnOrganSurgeryItemClick(p1);
		}
	}
}
