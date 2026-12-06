using System;
using UnityEngine;
using UnityEngine.UI;

public class SkipShowCtrl : MonoBehaviour
{
	[SerializeField]
	private Button SkipBtn;

	[SerializeField]
	public GameObject mTips;

	public Action onSkip;

	public bool UseSkip = true;

	private void MDBLNECLGOF()
	{
		if (UseSkip)
		{
			if (mTips.activeSelf)
			{
				onSkip?.Invoke();
				CriWareAudioController.MEPBMKEGKME(IALFDIGGMIE.SoundSource);
			}
			else
			{
				mTips.SetActive(value: true);
			}
		}
	}

	public void NDKJFDMGKFD(Action EKKHGACDHMG)
	{
		onSkip = EKKHGACDHMG;
	}

	private void Awake()
	{
		SkipBtn.onClick.AddListener(MDBLNECLGOF);
	}
}
