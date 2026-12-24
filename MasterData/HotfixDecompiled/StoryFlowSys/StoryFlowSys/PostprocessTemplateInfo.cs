namespace StoryFlowSys
{
	[Serializable]
	[ExecuteAlways]
	public class PostprocessTemplateInfo
	{
		public int templateID;

		public GameObject templateInstance;

		public readonly List<object> owners = new List<object>();

		public bool hasOwner(object owner)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = ((num2 < owners.Count) ? 0 : 2);
					break;
				default:
					num2 = 0;
					goto IL_0089;
				case 4:
					num2 += 1;
					goto IL_0089;
				case 0:
					num = ((owners[num2] == owner) ? 1 : 4);
					break;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_0089:
					num = 5;
					break;
				}
			}
		}

		public bool AddOwner(object owner)
		{
			int num;
			if (owner != null)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 0:
					owners.Add(owner);
					return (byte)(1) != 0;
				}
				if (((PostprocessTemplateInfo)(this)).hasOwner((owner)))
				{
					break;
				}
				num = 0;
			}
			goto IL_0041;
		}

		public void PruneDeadOwners()
		{
			int num2 = default;
			UnityEngine.Object obj = default;
					goto __obf_state_97_default;
			__obf_state_97_0:
				num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0099;
			__obf_state_97_3:
				if ((UnityEngine.Object)(obj) == (UnityEngine.Object)(null))
				{
					goto __obf_state_97_4;
				}
				goto IL_0083;
			__obf_state_97_default:
				num2 = ExprUtility.Subtract((owners.Count), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0099;
			__obf_state_97_2:
				if (num2 >= 0)
				{
					goto __obf_state_97_5;
				}
				return;
			__obf_state_97_5:
				obj = owners[num2] as UnityEngine.Object;
				if ((object)obj != null)
				{
					goto __obf_state_97_3;
				}
				goto IL_0083;
			__obf_state_97_4:
				{
					owners.RemoveAt(num2);
					goto IL_0083;
				}
			IL_0083:
				goto __obf_state_97_0;
			IL_0099:
				goto __obf_state_97_2;


		}

		public int RemoveOwner(object owner)
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					goto IL_006d;
				case 2:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_006d;
				case 1:
					if (num2 < owners.Count)
					{
						num = 0;
						break;
					}
					goto IL_0075;
				case 0:
					num = ((owners[num2] != owner) ? 2 : 4);
					break;
				case 4:
					owners.RemoveAt(num2);
					goto IL_0075;
				case 3:
					{
						return owners.Count;
					}
					IL_0075:
					num = 3;
					break;
					IL_006d:
					num = 1;
					break;
				}
			}
		}
	}
}
