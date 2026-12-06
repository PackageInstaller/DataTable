public class ContentChooseMailCtrl : HotBehaviour
{
	public void CreateId()
	{
	}

	public void LoadingOldId()
	{
		TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentLoginAccount);
		ContentLoginAccountCtrl.Init();
	}

	public void OnClickReturn()
	{
		TraditionalChineseLoginSceneCtrl.inst.Show(TraditionalChineseLoginSceneCtrl.inst.ContentLogin);
		ContentLoginCtrl.Init();
	}
}
