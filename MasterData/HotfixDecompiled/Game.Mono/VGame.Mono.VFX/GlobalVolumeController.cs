namespace VGame.Mono.VFX
{
	[ExecuteInEditMode]
	public class GlobalVolumeController : VolumeControllerBase
	{
		public static GlobalVolumeController _instance;

		public static GlobalVolumeController Instance => _instance;

		private new void OnEnable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((VolumeControllerBase)(this)).OnEnable();
					if (!(UnityEngine.Object)(_instance) == (UnityEngine.Object)(null))
					{
						break;
					}
					goto IL_0035;
				case 1:
					{
						if (!((Behaviour)(_instance)).isActiveAndEnabled)
						{
							goto IL_0035;
						}
						return;
					}
					IL_0035:
					_instance = this;
					return;
				}
				num = 1;
			}
		}

		private new void OnDisable()
		{
			switch (0)
			{
			}
			((VolumeControllerBase)(this)).OnDisable();
			if ((UnityEngine.Object)(_instance) == (UnityEngine.Object)(this))
			{
				_instance = null;
			}
		}
	}
}
