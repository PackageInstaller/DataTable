namespace VGame.Mono.VFX
{
	public class EffectCounter : SingletonBase<EffectCounter>
	{
		private Dictionary<int, EffectController> effectList = new Dictionary<int, EffectController>();

		public void AddEffect(EffectController controller)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (effectList.ContainsKey(((UnityEngine.Object)(controller)).GetInstanceID()))
					{
						return;
					}
					break;
				case 0:
					effectList.Add(((UnityEngine.Object)(controller)).GetInstanceID(), controller);
					return;
				}
				num = 0;
			}
		}

		public void RemoveEffect(EffectController controller)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					effectList.Remove(((UnityEngine.Object)(controller)).GetInstanceID());
					return;
				}
				if (effectList.ContainsKey(((UnityEngine.Object)(controller)).GetInstanceID()))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public bool CheckHasAnyEffect()
		{
			return effectList.Count > 0;
		}
	}
}
