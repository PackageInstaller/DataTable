namespace GCloud.GPM
{
	internal class GPMCallBackComponent : MonoBehaviour
	{
		public void GPMOnMarkLevelLoad(string sceneId)
		{
			GPMAgent.OnMarkLevelLoadNotify(sceneId);
		}

		public void GPMOnSetQuality(string qualityString)
		{
			GPMAgent.OnQualityNotify(qualityString);
		}

		public void GPMOnLog(string logString)
		{
			UnityEngine.Debug.Log("logString: " + logString);
			string[] array = logString.Replace("[GPM]", "").Replace("__", "_").Split(new char[1] { '_' });
			if (array.Length == 2)
			{
				int.TryParse(array[0], out var result);
				string extMsg = array[1];
				GPMAgent.OnLogNotify(result, "", extMsg);
			}
		}

		public void GPMOnFpsNotify(string fpsString)
		{
			UnityEngine.Debug.Log("fpsString: " + fpsString);
		}
	}
}
