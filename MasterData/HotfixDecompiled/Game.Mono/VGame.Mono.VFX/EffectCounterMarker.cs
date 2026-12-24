namespace VGame.Mono.VFX
{
	[DisallowMultipleComponent]
	public class EffectCounterMarker : MonoBehaviour
	{
		private EffectController _handle;

		private void Awake()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					_handle = ((UnityEngine.Component)(this)).GetComponent<EffectController>();
					if ((UnityEngine.Object)(_handle) == (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					_handle = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<EffectController>();
					((Behaviour)(_handle)).enabled = (((byte)(0))) != 0;
					return;
				}
				num = 1;
			}
		}

		private void OnEnable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((EffectCounter)(SingletonBase<EffectCounter>.Instance)).AddEffect((EffectController)(_handle));
					return;
				}
				if ((UnityEngine.Object)(_handle) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void OnDisable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_handle) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((EffectCounter)(SingletonBase<EffectCounter>.Instance)).RemoveEffect((EffectController)(_handle));
					return;
				}
				num = 1;
			}
		}
	}
}
