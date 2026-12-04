using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIFloatNotice : UIBaseWindow
{
	protected class UIB_UIFloatNotice
	{
		public GameObject uIN_FloatNotice { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("uIN_FloatNotice", out var value);
			uIN_FloatNotice = value;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIFloatNotice",
		layer = EUILayer.Notify,
		businessType = 2,
		permanent = true
	};

	private UIItemPool<UIN_FloatNotice> _poolNotice;

	private Queue<string> _waitingTexts = new Queue<string>();

	private int nodeShowing;

	private float showNodeStartTime;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIFloatNotice ui { get; set; }

	private UIMsgDispatcher currMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIFloatNotice();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		isUpdate = true;
		_poolNotice = InitPool<UIN_FloatNotice>(ui.uIN_FloatNotice);
		showNodeStartTime = float.MinValue;
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_FloatNotice uD_FloatNotice = (UD_FloatNotice)data;
		_waitingTexts.Enqueue(uD_FloatNotice.text);
		ShowNode().Forget();
	}

	protected override void OnUpdate(float dt, float unscaledDt)
	{
		base.OnUpdate(dt, unscaledDt);
		if (Time.realtimeSinceStartup - showNodeStartTime >= 0.4f && nodeShowing < 6 && _waitingTexts.Count > 0)
		{
			ShowNode().Forget();
		}
	}

	protected override void OnHide()
	{
		_poolNotice.HideAll();
		showNodeStartTime = float.MinValue;
	}

	protected override void AddMsgListeners()
	{
		base.AddMsgListeners();
	}

	protected override void OnDispose()
	{
		_poolNotice.Dispose();
	}

	private async UniTask ShowNode()
	{
		if (!(Time.realtimeSinceStartup - showNodeStartTime < 0.4f))
		{
			showNodeStartTime = Time.realtimeSinceStartup;
			nodeShowing++;
			string data = _waitingTexts.Dequeue();
			UIN_FloatNotice node = _poolNotice.GetOne(isShow: false);
			await node.Show(data);
			_poolNotice.HideOne(node);
			nodeShowing--;
			if (nodeShowing == 0 && _waitingTexts.Count == 0)
			{
				Close();
			}
		}
	}
}
