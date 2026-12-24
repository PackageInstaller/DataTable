namespace GCloud.GPM
{
	public interface IGPMService
	{
		string GetSDKVersion();

		int InitContext(string appId, bool debug);

		void SetOpenId(string openId);

		void SetResourceVersion(string version);

		void MarkLevelLoad(string sceneName);

		void MarkLevelLoadCompleted();

		void MarkLevelFin();

		void SetServerInfo(string zoneId, string roomIp);

		void BeginExtTag(string tagName);

		void EndExtTag(string tagName);

		void BeginTag(string tagName);

		void EndTag();

		void PostEvent(int key, string value);

		void ReportEvent(string eventName, Dictionary<string, string> eventParams);

		void CheckDeviceClass(string domainName);

		void CheckDeviceClassAsync(string domainName, GPMDeviceLevelEventHandle handler);

		void BeginExclude();

		void EndExclude();

		void SetSceneQuality(int sceneQuality);

		void SetDeviceLevel(int deviceLevel);

		void DetectInTimeout();

		void PostNetworkLatency(int mills);

		void BeginTupleWrap(string tupleName);

		void EndTupleWrap();

		void PostValueF(string category, string key, float a);

		void PostValueF(string category, string key, float a, float b);

		void PostValueF(string category, string key, float a, float b, float c);

		void PostValueI(string category, string key, int a);

		void PostValueI(string category, string key, int a, int b);

		void PostValueI(string category, string key, int a, int b, int c);

		void PostValueS(string category, string key, string value);

		void PostStepEvent(string category, int stepId, int status, int code, string msg, string extraKey, bool authorize, bool finish);

		void LinkLastStepEventSession(string eventName);

		void InitStepEventContext();

		void ReleaseStepEventContext();
	}
}
