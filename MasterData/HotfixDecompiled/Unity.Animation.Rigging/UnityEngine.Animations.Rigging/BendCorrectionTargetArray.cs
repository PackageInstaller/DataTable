namespace UnityEngine.Animations.Rigging
{
	[Serializable]
	public struct BendCorrectionTargetArray
	{
		public const int k_MaxLength = 8;

		[SerializeField]
		[NotKeyable]
		private int m_Length;

		[SyncSceneToStream]
		[SerializeField]
		private BendCorrectionTarget m_Item0;

		[SyncSceneToStream]
		[SerializeField]
		private BendCorrectionTarget m_Item1;

		[SyncSceneToStream]
		[SerializeField]
		private BendCorrectionTarget m_Item2;

		[SerializeField]
		[SyncSceneToStream]
		private BendCorrectionTarget m_Item3;

		[SyncSceneToStream]
		[SerializeField]
		private BendCorrectionTarget m_Item4;

		[SerializeField]
		[SyncSceneToStream]
		private BendCorrectionTarget m_Item5;

		[SyncSceneToStream]
		[SerializeField]
		private BendCorrectionTarget m_Item6;

		[SyncSceneToStream]
		[SerializeField]
		private BendCorrectionTarget m_Item7;

		public int Count => m_Length;

		public BendCorrectionTarget this[int index]
		{
			get
			{
				CheckOutOfRangeIndex(index);
				return Get(index);
			}
			set
			{
				CheckOutOfRangeIndex(index);
				Set(index, value);
			}
		}

		public void Add(BendCorrectionTarget target)
		{
			if (m_Length >= 8)
			{
				throw new ArgumentException($"This array cannot have more than '{8}' items.");
			}
			Set(m_Length, target);
			m_Length++;
		}

		public void Clear()
		{
			m_Length = 0;
		}

		public static void OnValidate(ref BendCorrectionTargetArray array)
		{
			array.m_Length = Mathf.Clamp(array.m_Length, 0, 8);
			for (int i = 0; i < 8; i++)
			{
				BendCorrectionTarget target = array.Get(i);
				target.weight = target.weight;
				array.Set(i, target);
			}
		}

		private void CheckOutOfRangeIndex(int index)
		{
			if (index < 0 || index >= m_Length)
			{
				throw new IndexOutOfRangeException($"Index {index} is out of range of '{m_Length}' Length.");
			}
		}

		private BendCorrectionTarget Get(int index)
		{
			return index switch
			{
				0 => m_Item0, 
				1 => m_Item1, 
				2 => m_Item2, 
				3 => m_Item3, 
				4 => m_Item4, 
				5 => m_Item5, 
				6 => m_Item6, 
				_ => m_Item7, 
			};
		}

		private void Set(int index, BendCorrectionTarget target)
		{
			switch (index)
			{
			case 0:
				m_Item0 = target;
				break;
			case 1:
				m_Item1 = target;
				break;
			case 2:
				m_Item2 = target;
				break;
			case 3:
				m_Item3 = target;
				break;
			case 4:
				m_Item4 = target;
				break;
			case 5:
				m_Item5 = target;
				break;
			case 6:
				m_Item6 = target;
				break;
			default:
				m_Item7 = target;
				break;
			}
		}
	}
}
