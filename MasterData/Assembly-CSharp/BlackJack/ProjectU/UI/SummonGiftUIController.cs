using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using ProBuilder2.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SummonGiftUIController : UIControllerBase
{
	public Action ActionOnClose;

	private List<ISummonUnit> m_itemChain = new List<ISummonUnit>();

	private GameObjectPool<SummonGiftItem> m_littleGiftPool = new GameObjectPool<SummonGiftItem>();

	private GameObjectPool<SummonGiftItem> m_bigGiftPool = new GameObjectPool<SummonGiftItem>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainCtrl;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_closeBtn;

	[AutoBind("./Detail/SummonGiftGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_giftItemRoot;

	[AutoBind("./Detail/SummonGiftGroup/SummonGiftItemLittle", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_littleGiftItem;

	[AutoBind("./Detail/SummonGiftGroup/SummonGiftItemBig", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bigGiftItem;

	[AutoBind("./Detail/SummonGiftGroup/LineGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_linesRoot;

	[AutoBind("./Detail/SummonGiftGroup/DummyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_dummyRoot;

	[AutoBind("./Detail/Title/TextNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_drawTimesText;

	[AutoBind("./Detail/Title/TitleText/HuTongImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_shareStateCtrl;

	[AutoBind("./Detail/Title/DianCangText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_shareTipText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_littleGiftPool.Setup(m_littleGiftItem, m_giftItemRoot);
		m_bigGiftPool.Setup(m_bigGiftItem, m_giftItemRoot);
		m_littleGiftItem.SetActiveSafely(_1: false);
		m_bigGiftItem.SetActiveSafely(_1: false);
		m_closeBtn.AddClickListener(OnCloseBtnClick);
		Transform[] array = m_linesRoot.GetComponentsInChildren<Transform>().Remove(m_linesRoot.transform);
		Transform[] array2 = m_dummyRoot.GetComponentsInChildren<Transform>().Remove(m_dummyRoot.transform);
		Camera componentInParent = GetComponentInParent<Camera>();
		if (componentInParent != null)
		{
			InitChain(array, array2, componentInParent);
		}
	}

	public void Show(List<SummonDropItem> _1, int _1, int _1)
	{
		m_bigGiftPool.Deactive();
		m_littleGiftPool.Deactive();
		int num = 0;
		foreach (ISummonUnit unit in m_itemChain)
		{
			unit.DummyTransform.SetActiveSafely(_1: false);
			if (num >= _1.Count)
			{
				continue;
			}
			unit.DummyTransform.SetActiveSafely(_1: true);
			if (unit.UnitType == SummonUnitType.Gift && num < _1.Count && unit is GiftNode giftNode)
			{
				SummonGiftItem summonGiftItem = (giftNode.IsBigGiftNode ? m_bigGiftPool.Allocate() : m_littleGiftPool.Allocate());
				summonGiftItem.gameObject.SetParent(giftNode.DummyTransform.gameObject);
				summonGiftItem.transform.localPosition = Vector3.zero;
				SummonDropItem dropItemInfo = _1.get_Item(num);
				summonGiftItem.FillInfo(dropItemInfo);
				summonGiftItem.AvtionOnSummonGiftBtnClick = () =>
				{
					CommonItemIconUIController.ShowDefaultItemClickDesc(dropItemInfo.bagItem.m_type, dropItemInfo.bagItem.m_itemId, unit.DummyTransform.gameObject);
				};
				num++;
			}
		}
		m_drawTimesText.SetTextSafely(_1);
		m_mainCtrl.SetToUIStateExtra("Show");
		ConfigDataPresentFormShareGroupInfo configDataPresentFormShareGroupInfo = ConfigDataLoader.Instance.GetConfigDataPresentFormShareGroupInfo(_1);
		m_shareStateCtrl.SetToUIStateExtra((configDataPresentFormShareGroupInfo != null) ? "Show" : "Hide");
		if (configDataPresentFormShareGroupInfo == null)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (int cardPoolId in configDataPresentFormShareGroupInfo.CardPoolIds)
		{
			ConfigDataCardPoolInfo configDataCardPoolInfo = ConfigDataLoader.Instance.GetConfigDataCardPoolInfo(cardPoolId);
			stringBuilder.AppendFormat("[{0}]", configDataCardPoolInfo.Name);
		}
		m_shareTipText.SetTextSafely(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SelectCardPresentShareTip), stringBuilder.ToString()));
	}

	public void Close(Action _1)
	{
		_1?.Invoke();
	}

	private void OnCloseBtnClick()
	{
		if (ActionOnClose != null)
		{
			ActionOnClose();
		}
	}

	private void InitChain(Transform[] _1, Transform[] _1, Camera _1)
	{
		if (_1.Length - _1.Length != 1)
		{
			Debug.LogWarning("dummyLines.count - dummyItems.count != 1");
		}
		Transform[] array = _1.OrderBy((Transform transform) => _1.WorldToScreenPoint(transform.position).x).ToArray();
		Transform[] array2 = _1.OrderBy((Transform transform) => _1.WorldToScreenPoint(transform.position).x).ToArray();
		m_itemChain.Clear();
		for (int num = 0; num < Math.Max(array.Length, array2.Length); num++)
		{
			if (num < array2.Length)
			{
				m_itemChain.Add(new GiftNode(array2[num]));
			}
			if (num < array.Length)
			{
				m_itemChain.Add(new LineNode(array[num]));
			}
		}
	}
}
