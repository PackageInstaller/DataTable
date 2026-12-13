using System;
using System.Collections.Generic;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.UI;

public class TestSpineCtrl : MonoBehaviour
{
	[SerializeField]
	private GameObject m_btnPrefab;

	[SerializeField]
	private Button m_clearEyeBtn;

	[SerializeField]
	private Button m_clearMouthBtn;

	[SerializeField]
	private Button m_greyBgBtn;

	[SerializeField]
	private Button m_whiteBgBtn;

	[SerializeField]
	private Button m_blackBgBtn;

	[SerializeField]
	private GameObject m_greyBgObj;

	[SerializeField]
	private GameObject m_whiteBgObj;

	[SerializeField]
	private GameObject m_blackBgObj;

	[SerializeField]
	private Button m_refreshBtn;

	[SerializeField]
	private Button m_halfBtn;

	[SerializeField]
	private Button m_fullBtn;

	[SerializeField]
	private GameObject m_spineRoot;

	[SerializeField]
	private Vector3 halfRootPos;

	[SerializeField]
	private Vector3 halfRootScale = Vector3.one;

	[SerializeField]
	private Vector3 fullRootPos;

	[SerializeField]
	private Vector3 fullRootScale = Vector3.one;

	private SkeletonGraphic m_curGraphic;

	private List<SkeletonGraphic> m_initedGraphicList = new List<SkeletonGraphic>();

	private string m_bodyAnimName;

	private string m_eyeAnimName;

	private string m_mouthAnimName;

	private SkeletonGraphic curGraphic => m_curGraphic;

	private void Start()
	{
		m_clearEyeBtn.onClick.AddListener(() =>
		{
			curGraphic.AnimationState.ClearTrack(1);
			string animationName = curGraphic.AnimationState.GetCurrent(0).Animation.Name;
			curGraphic.AnimationState.SetAnimation(0, curGraphic.startingAnimation, loop: true);
			curGraphic.Update();
			curGraphic.AnimationState.SetAnimation(0, animationName, loop: true);
			m_eyeAnimName = null;
			ResetBtnsState();
		});
		m_clearMouthBtn.onClick.AddListener(() =>
		{
			curGraphic.AnimationState.ClearTrack(2);
			string animationName = curGraphic.AnimationState.GetCurrent(0).Animation.Name;
			curGraphic.AnimationState.SetAnimation(0, curGraphic.startingAnimation, loop: true);
			curGraphic.Update();
			curGraphic.AnimationState.SetAnimation(0, animationName, loop: true);
			m_mouthAnimName = null;
			ResetBtnsState();
		});
		m_greyBgBtn.onClick.AddListener(() =>
		{
			m_greyBgObj.SetActive(value: true);
			m_whiteBgObj.SetActive(value: false);
			m_blackBgObj.SetActive(value: false);
		});
		m_whiteBgBtn.onClick.AddListener(() =>
		{
			m_greyBgObj.SetActive(value: false);
			m_whiteBgObj.SetActive(value: true);
			m_blackBgObj.SetActive(value: false);
		});
		m_blackBgBtn.onClick.AddListener(() =>
		{
			m_greyBgObj.SetActive(value: false);
			m_whiteBgObj.SetActive(value: false);
			m_blackBgObj.SetActive(value: true);
		});
		m_refreshBtn.onClick.AddListener(Refresh);
		m_halfBtn.onClick.AddListener(OnHalfBtnClicked);
		m_fullBtn.onClick.AddListener(OnFullBtnClicked);
		Refresh();
	}

	private void OnHalfBtnClicked()
	{
		m_spineRoot.transform.localPosition = halfRootPos;
		m_spineRoot.transform.localScale = halfRootScale;
	}

	private void OnFullBtnClicked()
	{
		m_spineRoot.transform.localPosition = fullRootPos;
		m_spineRoot.transform.localScale = fullRootScale;
	}

	private void Refresh()
	{
		SkeletonGraphic skeletonGraphic = null;
		for (int i = 0; i < m_spineRoot.transform.childCount; i++)
		{
			SkeletonGraphic componentInChildren = m_spineRoot.transform.GetChild(i).GetComponentInChildren<SkeletonGraphic>();
			if (componentInChildren != null)
			{
				componentInChildren.gameObject.SetActive(value: false);
				skeletonGraphic = componentInChildren;
			}
		}
		if (skeletonGraphic != null)
		{
			SetSpineActive(skeletonGraphic);
		}
	}

	private void SetSpineActive(SkeletonGraphic _1)
	{
		if (_1 != curGraphic)
		{
			m_bodyAnimName = _1.startingAnimation;
			m_eyeAnimName = null;
			m_mouthAnimName = null;
		}
		m_curGraphic = _1;
		_1.gameObject.SetActive(value: true);
		if (!m_initedGraphicList.Contains(_1))
		{
			_1.Initialize(overwrite: false);
			_1.transform.localPosition = Vector3.zero;
			m_initedGraphicList.Add(_1);
		}
		List<Spine.Animation> list = new List<Spine.Animation>(_1.SkeletonData.Animations.ToArray());
		list.Sort((Spine.Animation animation, Spine.Animation animation2) => (animation != null && animation2 != null) ? string.Compare(animation.Name, animation2.Name, StringComparison.Ordinal) : 0);
		for (int num = m_btnPrefab.transform.parent.childCount - 1; num >= 0; num--)
		{
			Transform child = m_btnPrefab.transform.parent.GetChild(num);
			if (!(m_btnPrefab.transform == m_btnPrefab.transform.parent.GetChild(num)))
			{
				UnityEngine.Object.Destroy(child.gameObject);
			}
		}
		m_btnPrefab.SetActive(value: true);
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			if (list.get_Item(num2) == null)
			{
				continue;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(m_btnPrefab, m_btnPrefab.transform.parent);
			string animName = list.get_Item(num2).Name;
			gameObject.transform.Find("Text").GetComponent<Text>().text = animName;
			gameObject.GetComponent<Button>().onClick.AddListener(() =>
			{
				int num3;
				if (animName.Contains("eye"))
				{
					num3 = 1;
					m_eyeAnimName = animName;
				}
				else if (animName.Contains("mouth"))
				{
					num3 = 2;
					m_mouthAnimName = animName;
				}
				else
				{
					num3 = 0;
					m_bodyAnimName = animName;
				}
				_1.AnimationState.SetAnimation(num3, animName, num3 != 1);
				ResetBtnsState();
			});
		}
		m_btnPrefab.SetActive(value: false);
		ResetBtnsState();
	}

	private void ResetBtnsState()
	{
		for (int num = m_btnPrefab.transform.parent.childCount - 1; num >= 0; num--)
		{
			Transform child = m_btnPrefab.transform.parent.GetChild(num);
			if (!(m_btnPrefab.transform == m_btnPrefab.transform.parent.GetChild(num)))
			{
				string text = child.Find("Text").GetComponent<Text>().text;
				child.Find("Highlight").gameObject.SetActive(text == m_bodyAnimName || text == m_eyeAnimName || text == m_mouthAnimName);
			}
		}
	}
}
