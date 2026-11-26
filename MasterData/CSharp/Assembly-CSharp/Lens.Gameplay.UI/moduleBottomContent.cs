using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class moduleBottomContent : UIModule
{
	public class moduleBottomContentOptions : UIOptions
	{
		public ulong guid;

		public int itemId;

		public bool bUsing;

		public double deadTime;

		public override void OnReset()
		{
			base.OnReset();
			itemId = 0;
			guid = 0uL;
			bUsing = false;
			deadTime = 0.0;
		}
	}

	protected const string GO_LIMIT = "go_limit";

	protected const string GO_USING = "go_using";

	protected const string TXT_USING = "txt_using";

	protected const string MODULE_LIMIT_TIME = "module_limitTime";

	protected GameObjectBinderWrapBool m_goLimit;

	protected GameObjectBinderWrapBool m_goUsing;

	protected LTextMeshProUGUIBinderWrap<string> m_txtUsing;

	protected UIBindingBinderWrap<moduleLimitTime> m_moduleLimitTime;

	protected const string RECT_IMG_OWNER = "rect_img_owner";

	protected Component m_rectImgOwner;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectImgOwner = bind.GetComponent<Component>("rect_img_owner");
		m_goLimit = new GameObjectBinderWrapBool("go_limit", bind);
		m_goUsing = new GameObjectBinderWrapBool("go_using", bind);
		m_txtUsing = new LTextMeshProUGUIBinderWrap<string>("txt_using", bind);
		m_moduleLimitTime = new UIBindingBinderWrap<moduleLimitTime>("module_limitTime", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleLimitTime.Dispose();
	}

	public override void Created()
	{
		m_txtUsing.Value = TDWordsTable.GetData("ui_lens_working").words.value;
	}

	public override void Destroy()
	{
		LuaShitManager.GetTable("L_PhotoManager").DoAction("releaseHead", (object)this, LuaCallMode.Self);
		base.Destroy();
	}

	public void refreshView(moduleBottomContentOptions data)
	{
		m_goLimit.Value = data.deadTime != 0.0;
		moduleLimitTimeOptions moduleLimitTimeOptions2 = ClassManager.Get<moduleLimitTimeOptions>();
		moduleLimitTimeOptions2.guid = data.guid;
		moduleLimitTimeOptions2.itemId = data.itemId;
		moduleLimitTimeOptions2.bShowLimitTxt = false;
		moduleLimitTimeOptions2.deadTime = data.deadTime;
		m_moduleLimitTime.Value.refreshView(moduleLimitTimeOptions2);
		m_goUsing.Value = data.bUsing;
	}

	public void refreshUsing(bool bUsing)
	{
		m_goUsing.Value = bUsing;
	}
}
