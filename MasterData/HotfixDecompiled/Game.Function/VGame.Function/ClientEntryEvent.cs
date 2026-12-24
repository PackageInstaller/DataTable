namespace VGame.Function
{
	[Event(SceneType.Process)]
	public class ClientEntryEvent : AEvent<Evt_ClientEntry>
	{
		protected override void Run(Scene scene, Evt_ClientEntry args)
		{
			ET.Game.AddSingleton<HttpDnsManager>();
			Func<string, object> func = AssetCache.GetCachedAssetAutoLoad<object>;
			TraceRt.ViewEnter((261492177));
			BattleBootstrap.InitProcessLogic((Func<string, object>)(func));
			TraceRt.ViewExit();
			SceneLoadPipeline.Instance = new ClientSceneLoadPipeline();
			GCloudDefine.InitGCloud();
			((HttpDnsManager)(Singleton<HttpDnsManager>.Instance)).Initialize();
		}
	}
}
