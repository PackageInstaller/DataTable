namespace VGame.Battle.Model
{
	public class ModifierList
	{
		private NumericOp[] items;

		private int nextId = ExprUtility.Xor((-2097817526), (-2097817525));

		private int version = 1;

		private int count;

		private FP total;

		public FP Total => total;

		public int Count => count;

		public int Version => version;

		public ModifierList(int capacity = 4)
		{
			items = new NumericOp[capacity];
			count = 0;
			total = FP.Zero;
		}

		public NumericOp Get(int index)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return items[index];
			}
			TraceRt.E1((463932148), (index));
			goto IL_0041;
		}

		public ModifierHandle Add(int nid, int part, FP value, object owner)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_01b7;
			IL_01b7:
			num = 6;
			goto IL_000b;
			IL_000b:
			ref NumericOp reference2 = default;
			FP fP2 = default;
			ModifierList modifierList4 = default;
			int num6 = default;
			int num4 = default;
			NumericOp numericOp = default;
			FP fP3 = default;
			ModifierList modifierList5 = default;
			int num2 = default;
			ModifierList modifierList = default;
			while (true)
			{
				ref NumericOp reference;
				FP fP;
				ModifierList modifierList3;
				int num5;
				ModifierList modifierList6;
				FP fP4;
				ModifierList modifierList2;
				int num3;
				switch (num)
				{
				case 4:
					reference = ref reference2;
					fP = fP2;
					modifierList3 = modifierList4;
					num5 = TraceRt.WI((num6), (292309646));
					goto IL_01d4;
				case 0:
				{
					ref NumericOp reference3 = ref reference2;
					FP value2 = fP2;
					modifierList4.nextId = num6;
					reference3 = new NumericOp(value2, num4, owner);
					items[count] = numericOp;
					modifierList6 = this;
					fP4 = (total) + (numericOp.Value);
					if (TraceRt.On)
					{
						fP3 = fP4;
						modifierList5 = modifierList6;
						num = 5;
						continue;
					}
					goto IL_01f5;
				}
				case 6:
					if (count >= items.Length)
					{
						num = 8;
						continue;
					}
					goto IL_01a1;
				case 5:
					modifierList6 = modifierList5;
					fP4 = __TraceHelpers.W_FP((fP3), (450572132));
					goto IL_01f5;
				case 8:
					((ModifierList)(this)).Resize();
					goto IL_01a1;
				case 3:
					modifierList5.total = fP3;
					modifierList2 = this;
					num3 = count + (1);
					if (TraceRt.On)
					{
						num2 = num3;
						modifierList = modifierList2;
						num = 7;
						continue;
					}
					goto IL_0213;
				case 2:
					reference = ref numericOp;
					fP = value;
					modifierList3 = this;
					num4 = nextId;
					num5 = ExprUtility.Add((num4), (1));
					if (TraceRt.On)
					{
						num6 = num5;
						modifierList4 = modifierList3;
						fP2 = fP;
						reference2 = ref reference;
						num = 4;
						continue;
					}
					goto IL_01d4;
				case 7:
					modifierList2 = modifierList;
					num3 = TraceRt.WI((num2), (201092322));
					goto IL_0213;
				case 1:
					{
						modifierList.count = num2;
						return new ModifierHandle(nid, part, numericOp.Id, version);
					}
					IL_01d4:
					num6 = num5;
					modifierList4 = modifierList3;
					fP2 = fP;
					reference2 = ref reference;
					num = 0;
					continue;
					IL_01f5:
					fP3 = fP4;
					modifierList5 = modifierList6;
					num = 3;
					continue;
					IL_0213:
					num2 = num3;
					modifierList = modifierList2;
					num = 1;
					continue;
					IL_01a1:
					num = 2;
					continue;
				}
				break;
			}
			int num7 = 193241128;
			long serializedValue = value._serializedValue;
			TraceRt.E3((num7), (nid), (part), ((int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))))));
			goto IL_01b7;
		}

		public bool RemoveByHandle(ModifierHandle handle)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000c;
			}
			goto IL_00ee;
			IL_00ee:
			num = 1;
			goto IL_000c;
			IL_000c:
			ModifierList modifierList = default;
			int num2 = default;
			int num5 = default;
			int num3 = default;
			FP fP = default;
			ModifierList modifierList2 = default;
			int num4 = default;
			while (true)
			{
				ModifierList modifierList3;
				int num6;
				ModifierList modifierList4;
				FP fP2;
				switch (num)
				{
				case 3:
					modifierList3 = modifierList;
					num6 = TraceRt.WI((num2), (462400722));
					goto IL_028c;
				case 8:
					items[num5] = items[num3];
					goto IL_0250;
				case 14:
				{
					NumericOp numericOp = items[num5];
					modifierList4 = this;
					fP2 = (total) - (numericOp.Value);
					if (TraceRt.On)
					{
						fP = fP2;
						modifierList2 = modifierList4;
						num = 2;
						continue;
					}
					goto IL_026c;
				}
				case 12:
					num = ((num5 >= count) ? 4 : 11);
					continue;
				case 10:
					items[num3] = default;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 11:
					num = ((items[num5].Id != handle.Id) ? 7 : 14);
					continue;
				case 7:
					num5 += 1;
					goto IL_00bc;
				case 13:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00bc;
				case 2:
					modifierList4 = modifierList2;
					fP2 = __TraceHelpers.W_FP((fP), (96353081));
					goto IL_026c;
				case 6:
					return (byte)(0) != 0;
				case 1:
					num = ((handle.Version != version) ? 6 : 13);
					continue;
				case 5:
					modifierList2.total = fP;
					modifierList3 = this;
					num4 = count - (1);
					num6 = num4;
					if (TraceRt.On)
					{
						num2 = num6;
						modifierList = modifierList3;
						num = 3;
						continue;
					}
					goto IL_028c;
				case 0:
					modifierList.count = num2;
					num3 = num4;
					if (num5 != num3)
					{
						num = 8;
						continue;
					}
					goto IL_0250;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_0250:
					num = 10;
					continue;
					IL_028c:
					num2 = num6;
					modifierList = modifierList3;
					num = 0;
					continue;
					IL_00bc:
					num = 12;
					continue;
					IL_026c:
					fP = fP2;
					modifierList2 = modifierList4;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((0x30CB7F05 ^ 890816151));
			goto IL_00ee;
		}

		public FP GetByHandle(ModifierHandle handle)
		{
			int num = 5;
			int num2 = default;
			int id = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return items[num2].Value;
				case 2:
					num = ((items[num2].Id != id) ? 1 : 4);
					break;
				case 1:
					num2 += 1;
					goto IL_00c5;
				default:
					if (handle.Version != version)
					{
						return FP.Zero;
					}
					num = 0;
					break;
				case 0:
					id = handle.Id;
					num2 = 0;
					goto IL_00c5;
				case 3:
					{
						if (num2 < count)
						{
							num = 2;
							break;
						}
						return FP.Zero;
					}
					IL_00c5:
					num = 3;
					break;
				}
			}
		}

		public void ModifyByHandle(ModifierHandle handle, FP newValue)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_016d;
			IL_016d:
			num = 6;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			ModifierList modifierList = default;
			FP fP = default;
			int id = default;
			while (true)
			{
				ModifierList modifierList2;
				FP fP2;
				switch (num)
				{
				case 7:
					num2 += 1;
					goto IL_008a;
				case 3:
					modifierList.total = fP;
					return;
				case 4:
				{
					FP value = items[num2].Value;
					items[num2].Value = newValue;
					modifierList2 = this;
					fP2 = ((total) - (value)) + (newValue);
					if (TraceRt.On)
					{
						fP = fP2;
						modifierList = modifierList2;
						num = 8;
						continue;
					}
					goto IL_01b9;
				}
				case 5:
					id = handle.Id;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_008a;
				case 0:
					if (num2 >= count)
					{
						return;
					}
					num = 1;
					continue;
				case 8:
					modifierList2 = modifierList;
					fP2 = __TraceHelpers.W_FP((fP), (ExprUtility.Add((-105528949), (178995997))));
					goto IL_01b9;
				case 6:
					if (handle.Version != version)
					{
						return;
					}
					num = 5;
					continue;
				case 1:
					{
						num = ((items[num2].Id == id) ? 4 : 7);
						continue;
					}
					IL_008a:
					num = 0;
					continue;
					IL_01b9:
					fP = fP2;
					modifierList = modifierList2;
					num = 3;
					continue;
				}
				break;
			}
			int num3 = ExprUtility.Multiply((1227912691), (1637403859));
			long serializedValue = newValue._serializedValue;
			TraceRt.E1((num3), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_016d;
		}

		public void Clear()
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_0094;
			IL_0094:
			num = 3;
			goto IL_000b;
			IL_000b:
			int num4 = default;
			ModifierList modifierList3 = default;
			ModifierList modifierList7 = default;
			FP fP = default;
			int num6 = default;
			ModifierList modifierList5 = default;
			ModifierList modifierList = default;
			int num2 = default;
			while (true)
			{
				ModifierList modifierList2;
				int num3;
				ModifierList modifierList8;
				FP fP2;
				ModifierList modifierList4;
				int num5;
				ModifierList modifierList6;
				int num7;
				switch (num)
				{
				case 3:
					modifierList2 = this;
					num3 = 0;
					if (TraceRt.On)
					{
						num4 = num3;
						modifierList3 = modifierList2;
						num = 1;
						continue;
					}
					goto IL_0167;
				case 5:
					modifierList8 = modifierList7;
					fP2 = __TraceHelpers.W_FP((fP), (48052499));
					goto IL_0182;
				case 9:
					modifierList7.total = fP;
					modifierList4 = this;
					num5 = 1;
					if (TraceRt.On)
					{
						num6 = num5;
						modifierList5 = modifierList4;
						num = 4;
						continue;
					}
					goto IL_019f;
				case 8:
					modifierList6 = modifierList;
					num7 = TraceRt.WI((num2), (465728047));
					goto IL_01bd;
				case 0:
					modifierList3.count = num4;
					modifierList8 = this;
					fP2 = FP.Zero;
					if (TraceRt.On)
					{
						fP = fP2;
						modifierList7 = modifierList8;
						num = 5;
						continue;
					}
					goto IL_0182;
				case 2:
					modifierList5.nextId = num6;
					modifierList6 = this;
					num7 = version + (1);
					if (TraceRt.On)
					{
						num2 = num7;
						modifierList = modifierList6;
						num = 8;
						continue;
					}
					goto IL_01bd;
				case 4:
					modifierList4 = modifierList5;
					num5 = TraceRt.WI((num6), (61246618));
					goto IL_019f;
				case 1:
					modifierList2 = modifierList3;
					num3 = TraceRt.WI((num4), (9057405));
					goto IL_0167;
				case 6:
					{
						modifierList.version = num2;
						return;
					}
					IL_0182:
					fP = fP2;
					modifierList7 = modifierList8;
					num = 9;
					continue;
					IL_01bd:
					num2 = num7;
					modifierList = modifierList6;
					num = 6;
					continue;
					IL_0167:
					num4 = num3;
					modifierList3 = modifierList2;
					num = 0;
					continue;
					IL_019f:
					num6 = num5;
					modifierList5 = modifierList4;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((400324496));
			goto IL_0094;
		}

		private void Resize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_003c;
			IL_003c:
			num = 1;
			goto IL_0008;
			IL_0008:
			ModifierList modifierList = default;
			NumericOp[] array = default;
			while (true)
			{
				ModifierList modifierList2;
				NumericOp[] array3;
				switch (num)
				{
				case 0:
					modifierList2 = modifierList;
					array3 = array;
					TraceRt.WO((array3), (13320565));
					goto IL_00ae;
				case 1:
				{
					NumericOp[] array2 = new NumericOp[items.Length * 2];
					Array.Copy(items, array2, items.Length);
					modifierList2 = this;
					array3 = array2;
					if (TraceRt.On)
					{
						array = array3;
						modifierList = modifierList2;
						num = 0;
						continue;
					}
					goto IL_00ae;
				}
				case 3:
					{
						modifierList.items = array;
						return;
					}
					IL_00ae:
					array = array3;
					modifierList = modifierList2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-935373182), (-730173189))));
			goto IL_003c;
		}
	}
}
