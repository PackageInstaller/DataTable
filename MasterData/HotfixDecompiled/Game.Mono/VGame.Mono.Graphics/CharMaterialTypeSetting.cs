namespace VGame.Mono.Graphics
{
	public static class CharMaterialTypeSetting
	{
		private static readonly CharMaterialController.MaterialType[] DefaultTypes;

		private static readonly Dictionary<int, CharMaterialController.MaterialType[]> SpecialTypes;

		public static IReadOnlyList<CharMaterialController.MaterialType> GetAllowedMaterialTypes(int heroId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (heroId > 0)
					{
						goto IL_0016;
					}
					break;
				case 0:
				{
					if (SpecialTypes.TryGetValue(heroId, out var value))
					{
						return value;
					}
					break;
				}
				}
				break;
				IL_0016:
				num = 0;
			}
			return DefaultTypes;
		}

		static CharMaterialTypeSetting()
		{
			CharMaterialController.MaterialType[] array = new CharMaterialController.MaterialType[8];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.A00821A89816AFA5D5DE2F4A6F18E7794387D6AFDF78AFA94489748D33B1C8A2), 32, 211, -1150243914);
			DefaultTypes = array;
			Dictionary<int, CharMaterialController.MaterialType[]> dictionary = new Dictionary<int, CharMaterialController.MaterialType[]>();
			int key = 10600000;
			CharMaterialController.MaterialType[] array2 = new CharMaterialController.MaterialType[12];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array2, __ldtoken(<PrivateImplementationDetails>.F2C7EED46CA6AC33C9DA03DC57C0CA94B056BE72E2D9B654240E15250595CF37), 48, 123, -283358236);
			dictionary.Add(key, array2);
			int key2 = ExprUtility.Xor((256901955), (268201955));
			CharMaterialController.MaterialType[] array3 = new CharMaterialController.MaterialType[10];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array3, __ldtoken(<PrivateImplementationDetails>.59090F1808C4E4E9F066B7E4115C0011A70B65AC665C75FC61C46980F408090A), 40, 150, -240795964);
			dictionary.Add(key2, array3);
			SpecialTypes = dictionary;
		}
	}
}
