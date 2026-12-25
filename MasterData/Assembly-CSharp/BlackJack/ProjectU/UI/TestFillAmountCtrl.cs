using System;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TestFillAmountCtrl : MonoBehaviour
{
	public Button btn;

	public FillAmountController fillCtrl;

	public InputField l1;

	public InputField e1;

	public InputField l2;

	public InputField e2;

	public InputField maxl;

	public GameObject lvupObj;

	public bool isMaxZero;

	private float time;

	private void Start()
	{
		btn.onClick.AddListener(OnClick);
		FillAmountController fillAmountController = fillCtrl;
		fillAmountController.funcOnGetMaxValue = (Func<int, int>)Delegate.Combine(fillAmountController.funcOnGetMaxValue, new Func<int, int>(OnGetMaxValue));
		FillAmountController fillAmountController2 = fillCtrl;
		fillAmountController2.actionOnIdChanged = (Action<bool>)Delegate.Combine(fillAmountController2.actionOnIdChanged, new Action<bool>(OnIdChanged));
	}

	private int OnGetMaxValue(int p1)
	{
		if (isMaxZero && p1 == int.Parse(maxl.text))
		{
			return 0;
		}
		return p1 * 10;
	}

	private void OnIdChanged(bool p1)
	{
		time = 1f;
		lvupObj.SetActive(value: true);
	}

	private void OnClick()
	{
		fillCtrl.Ready(int.Parse(l1.text), int.Parse(e1.text), int.Parse(l2.text), int.Parse(e2.text), int.Parse(maxl.text));
		fillCtrl.Play(2f);
	}

	private void Update()
	{
		if (time > 0f)
		{
			time -= Time.deltaTime;
			if (time <= 0f)
			{
				lvupObj.SetActive(value: false);
				fillCtrl.Resume();
			}
		}
	}
}
