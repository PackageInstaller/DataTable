namespace VGame.Mono.Graphics
{
	[CreateAssetMenu(fileName = "VGameGhostEffectConfigs", menuName = "VGame/GhostEffectConfigs")]
	public class GhostEffectConfigs : ScriptableObject
	{
		public static string ConfigPath = "Assets/ArtRes/EffectsNew/Timelines/Ghost/VGameGhostEffectConfigs.asset";

		public SerializedDictionary<string, GhostEffectInfo> EffectCfgDict = new SerializedDictionary<string, GhostEffectInfo>();

		public List<string> EffectMatList = new List<string>();

		public List<string> EffectTimelineList = new List<string>();

		public List<string> EffectParticleList = new List<string>();

		public static GhostEffectConfigs GetDefaultConfig(UnityEngine.Component owner = null)
		{
			int num = 0;
			string fileNameWithoutExtension = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
					fileNameWithoutExtension = Path.GetFileNameWithoutExtension(ConfigPath);
					num = ((UnityEngine.Object)(owner) != (UnityEngine.Object)(null) ? 2 : 3);
					break;
				case 3:
					obj2 = ResManager.Load<object>((string)(fileNameWithoutExtension));
					goto IL_006c;
				case 2:
					obj2 = ResManager.Load<object>((string)(fileNameWithoutExtension), (UnityEngine.Component)(owner));
					goto IL_006c;
				case 1:
					{
						return obj as GhostEffectConfigs;
					}
					IL_006c:
					obj = obj2;
					num = 1;
					break;
				}
			}
		}
	}
}
