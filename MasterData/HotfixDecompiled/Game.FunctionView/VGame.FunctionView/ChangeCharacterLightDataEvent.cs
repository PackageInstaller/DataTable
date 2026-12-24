namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class ChangeCharacterLightDataEvent : AEvent<Evt_ChangeCharacterLightData>
	{
		protected override void Run(Scene scene, Evt_ChangeCharacterLightData argv)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CharMaterialController)(argv.materialController)).ChangeCharacterLight((CharacterLightData)(argv.characterLightData));
					return;
				}
				if ((UnityEngine.Object)(argv.materialController) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
