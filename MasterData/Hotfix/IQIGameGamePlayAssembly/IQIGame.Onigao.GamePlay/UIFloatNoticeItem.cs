using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIFloatNoticeItem : UIBaseWindow
{
	protected class UIB_UIFloatNoticeItem
	{
		public GameObject info { get; protected set; }

		public GameObject content { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("info", out var value);
			info = value;
			__binding.TryGetVariableValue<GameObject>("content", out var value2);
			content = value2;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIFloatNoticeItem",
		layer = EUILayer.Normal,
		businessType = 2
	};

	private UIItemPool<UIN_FloatNoticeItem> poolUnits;

	private Queue<(int, int)> datas = new Queue<(int, int)>();

	private bool isPlayingNodeShowAnimation;

	private int nodeShowing;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIFloatNoticeItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIFloatNoticeItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		isUpdate = true;
		poolUnits = InitPool<UIN_FloatNoticeItem>(ui.info);
		isPlayingNodeShowAnimation = false;
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_FloatNoticeItem uD_FloatNoticeItem = (UD_FloatNoticeItem)data;
		datas.Enqueue((uD_FloatNoticeItem.itemCid, uD_FloatNoticeItem.itemNum));
		ShowNode().Forget();
	}

	protected override void OnHide()
	{
		datas.Clear();
		poolUnits.HideAll();
		nodeShowing = 0;
		isPlayingNodeShowAnimation = false;
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnUpdate(float dt, float unscaledDt)
	{
		base.OnUpdate(dt, unscaledDt);
		if (!isPlayingNodeShowAnimation && (float)nodeShowing < 6f && datas.Count > 0)
		{
			ShowNode().Forget();
		}
	}

	protected override void OnDispose()
	{
		poolUnits.Dispose();
	}

	private async UniTask ShowNode()
	{
		if (!isPlayingNodeShowAnimation)
		{
			isPlayingNodeShowAnimation = true;
			nodeShowing++;
			UIN_FloatNoticeItem node = poolUnits.GetOne(isShow: false);
			var (itemCid, itemNum) = datas.Dequeue();
			await node.Show(itemCid, itemNum, () =>
			{
				isPlayingNodeShowAnimation = false;
			});
			poolUnits.HideOne(node);
			nodeShowing--;
			if (nodeShowing == 0 && datas.Count == 0)
			{
				Close();
			}
		}
	}
}
