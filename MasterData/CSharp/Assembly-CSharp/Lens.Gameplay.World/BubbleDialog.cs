using System;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.World;

public class BubbleDialog : MonoBehaviour
{
	public GameObject bubbleMsg;

	public GameObject txtMsg;

	private Camera mainCamera;

	private RectTransform bgTransfrom;

	private LText txt;

	private GameObject m_target;

	private float offset = 1.8f;

	private bool init;

	private UnityAction collection;

	private void Start()
	{
		mainCamera = CameraManager.mainCamera;
		transform.eulerAngles = Vector3.zero;
		bgTransfrom = bubbleMsg.GetComponent<RectTransform>();
		txt = txtMsg.GetComponent<LText>();
	}

	public void setBubbleDialogData(GameObject target, float height, UnityAction callback)
	{
		m_target = target;
		offset = height;
		collection = null;
		collection = (UnityAction)Delegate.Combine(collection, callback);
		bgTransfrom = bubbleMsg.GetComponent<RectTransform>();
		txt = txtMsg.GetComponent<LText>();
		transform.gameObject.SetActive(value: true);
		if (txt.preferredWidth <= 450f)
		{
			bgTransfrom.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, txt.preferredWidth + 20f);
		}
	}

	private void LateUpdate()
	{
		if (m_target == null)
		{
			collection?.Invoke();
		}
		else
		{
			if (!(m_target != null))
			{
				return;
			}
			transform.position = new Vector3(m_target.transform.position.x, m_target.transform.position.y + offset, m_target.transform.position.z);
			if (transform.gameObject.activeSelf)
			{
				float num = Vector3.Distance(mainCamera.transform.position, transform.position);
				if (num <= 1f)
				{
					bubbleMsg.transform.localScale = Vector3.zero;
				}
				else
				{
					if (num > 3f)
					{
						transform.position = new Vector3(m_target.transform.position.x, m_target.transform.position.y + offset + (num - 3f) / 50f, m_target.transform.position.z);
					}
					bubbleMsg.transform.localScale = new Vector3(1f * (num / 3f), 1f * (num / 3f), 1f * (num / 3f));
					txtMsg.transform.localScale = Vector3.one;
				}
				if (num >= 25f)
				{
					bubbleMsg.transform.localScale = Vector3.zero;
				}
			}
			FollowCamera();
		}
	}

	private void FollowCamera()
	{
		Quaternion identity = Quaternion.identity;
		identity.SetLookRotation(mainCamera.transform.forward, mainCamera.transform.up);
		bubbleMsg.transform.rotation = identity;
		txtMsg.transform.rotation = identity;
	}
}
