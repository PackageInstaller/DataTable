using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Managers;
using UnityEngine;

namespace Azur.Gameplay.UI;

[CSPage("pageQTECircle")]
public class PageQTECircle : Page, IUpdateSystem
{
	public const string Name = "pageQTECircle";

	public const string PrefabPath = "UI/Pages/MiniGame/QTELine/";

	private float m_QTENormalSpeed;

	private float m_QTECeaseDelta;

	private Transform m_Pointer;

	private Transform m_CircleRoot;

	private bool m_PageInit;

	private List<QTEBlockData> m_Blocks = new List<QTEBlockData>();

	private bool m_GameEnd;

	private float m_DynamicSpeed;

	private EInputMapType m_RestoredInputMap;

	private bool m_RestoredUIStatus;

	private Action m_SuccessCallback;

	private Action m_CancelCallback;

	public override void Created()
	{
		if (options is PageQTELineData pageQTELineData)
		{
			m_SuccessCallback = pageQTELineData.onSuccess;
			m_CancelCallback = pageQTELineData.onFail;
			m_QTENormalSpeed = pageQTELineData.speedNormal;
			m_QTECeaseDelta = pageQTELineData.speedNormal / pageQTELineData.speedEnd;
			m_Blocks.Clear();
			for (int i = 0; i < pageQTELineData.blockNames.Count; i++)
			{
				m_Blocks.Add(new QTEBlockData
				{
					order = i,
					width = pageQTELineData.blockWidth.get_Item(i),
					position = pageQTELineData.blockPos.get_Item(i),
					prefabName = pageQTELineData.blockNames.get_Item(i)
				});
			}
		}
	}

	public override void OnClose()
	{
		if (!m_GameEnd)
		{
			m_CancelCallback?.Invoke();
		}
		m_PageInit = false;
		InputManager.RemoveKeyListener(EInputKeyType.ETriggerPlayableInteractionAlter1, OnPointerClick);
		InputManager.SetInputmap(m_RestoredInputMap, m_RestoredUIStatus);
		OnCloseCallback();
	}

	public override void OnOpen()
	{
		m_RestoredInputMap = InputManager.currentInputMapType;
		m_RestoredUIStatus = InputManager.GetUIActionEnabled();
		InputManager.SetInputmap(EInputMapType.PageQTE, enableUI: true);
		InputManager.AddKeyListener(EInputKeyType.ETriggerPlayableInteractionAlter1, OnPointerClick);
		m_Pointer = bind.GetComponent<RectTransform>("pointer");
		m_CircleRoot = bind.GetComponent<RectTransform>("circleRoot");
		foreach (QTEBlockData block in m_Blocks)
		{
			GameObject gameObject = PrefabManager.Instance.Instantiate("UI/Pages/MiniGame/QTELine/" + block.prefabName + ".prefab", EAssetOperationModule.UI, m_CircleRoot);
			if ((bool)gameObject)
			{
				block.transform = gameObject.transform;
				block.transform.parent = m_CircleRoot;
				block.transform.localRotation = Quaternion.Euler(new Vector3(block.transform.localRotation.x, block.transform.localRotation.y, 0f - block.position));
				block.eulerAngles = block.transform.localRotation.eulerAngles.z;
			}
		}
		m_PageInit = true;
	}

	public void OnUpdate(float time)
	{
		if (m_PageInit)
		{
			MoveCircle();
		}
	}

	private void MoveCircle()
	{
		if (m_GameEnd)
		{
			if (m_DynamicSpeed <= 0f)
			{
				m_SuccessCallback?.Invoke();
				UIManager.Close("pageQTECircle");
			}
			else
			{
				m_DynamicSpeed -= m_QTECeaseDelta * Time.deltaTime;
				float z = (m_CircleRoot.localRotation.eulerAngles.z - m_DynamicSpeed * Time.deltaTime) % 360f;
				m_CircleRoot.localRotation = Quaternion.Euler(new Vector3(m_CircleRoot.localRotation.eulerAngles.x, m_CircleRoot.localRotation.eulerAngles.y, z));
			}
			return;
		}
		float z2 = (m_CircleRoot.localRotation.eulerAngles.z - m_QTENormalSpeed * Time.deltaTime) % 360f;
		m_CircleRoot.localRotation = Quaternion.Euler(new Vector3(m_CircleRoot.localRotation.eulerAngles.x, m_CircleRoot.localRotation.eulerAngles.y, z2));
		foreach (QTEBlockData block in m_Blocks)
		{
			block.eulerAngles = (block.eulerAngles - m_QTENormalSpeed * Time.deltaTime) % 360f;
		}
	}

	private void OnPointerClick(bool isPress)
	{
		bool flag = false;
		foreach (QTEBlockData block in m_Blocks)
		{
			if (Mathf.Abs(block.eulerAngles) > 360f - block.width / 2f || Mathf.Abs(block.eulerAngles) < block.width / 2f)
			{
				if (block.active)
				{
					block.active = false;
					RefreshBlocks();
					flag = true;
				}
				break;
			}
		}
	}

	private void RefreshBlocks()
	{
		bool flag = true;
		foreach (QTEBlockData block in m_Blocks)
		{
			if (!block.active)
			{
				block.transform.gameObject.SetActive(value: false);
			}
			else
			{
				flag = false;
			}
		}
		if (flag)
		{
			m_DynamicSpeed = m_QTENormalSpeed;
			m_GameEnd = true;
		}
	}
}
