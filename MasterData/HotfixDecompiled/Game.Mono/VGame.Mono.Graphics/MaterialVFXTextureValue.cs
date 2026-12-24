namespace VGame.Mono.Graphics
{
	[Serializable]
	public struct MaterialVFXTextureValue
	{
		public bool Animated;

		public Texture2D ConstantValue;

		public List<TextureSwitchKey> Keyframes;

		public Texture2D Evaluate(float normalizedTime)
		{
			TextureSwitchKey textureSwitchKey = default;
			int num2 = default;
			Texture2D result = default;
			float num3 = default;
						goto __obf_state_252_default;
			__obf_state_252_9:
				textureSwitchKey = Keyframes[num2];
				if (textureSwitchKey.NormalizedTime <= normalizedTime)
				{
					goto __obf_state_252_5;
				}
				goto IL_013f;
			__obf_state_252_7:
				if (num2 < Keyframes.Count)
				{
					goto __obf_state_252_9;
				}
				return result;
			__obf_state_252_4:
				return ConstantValue;
			__obf_state_252_0:
				num3 = textureSwitchKey.NormalizedTime;
				result = textureSwitchKey.Tex;
				goto IL_013f;
			__obf_state_252_2:
				result = ConstantValue;
				num3 = 338362722;
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0062;
			__obf_state_252_6:
				if (Keyframes.Count != 0)
				{
					goto __obf_state_252_2;
				}
				goto IL_0096;
			__obf_state_252_1:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_0062;
			__obf_state_252_5:
				if (textureSwitchKey.NormalizedTime >= num3)
				{
					goto __obf_state_252_0;
				}
				goto IL_013f;
			__obf_state_252_8:
				if (Keyframes != null)
				{
					goto __obf_state_252_6;
				}
				goto IL_0096;
			__obf_state_252_default:
				{
					if (Animated)
					{
						goto __obf_state_252_8;
					}
					goto IL_0096;
				}
			IL_0096:
				goto __obf_state_252_4;
			IL_013f:
				goto __obf_state_252_1;
			IL_0062:
				goto __obf_state_252_7;


		}

		public MaterialVFXTextureValue Clone()
		{
			int num = 3;
			ref MaterialVFXTextureValue reference3 = default;
			ref MaterialVFXTextureValue reference = default;
			object keyframes = default;
			MaterialVFXTextureValue result = default;
			while (true)
			{
				ref MaterialVFXTextureValue reference2;
				object obj;
				switch (num)
				{
				case 2:
					reference2 = ref reference3;
					obj = new List<TextureSwitchKey>(Keyframes);
					goto IL_0078;
				case 1:
					reference2 = ref reference3;
					obj = null;
					goto IL_0078;
				case 0:
					{
						reference.Keyframes = (List<TextureSwitchKey>)keyframes;
						return result;
					}
					IL_0078:
					keyframes = obj;
					reference = ref reference2;
					num = 0;
					continue;
				}
				result = new MaterialVFXTextureValue
				{
					Animated = Animated,
					ConstantValue = ConstantValue
				};
				if (Keyframes == null)
				{
					reference3 = ref result;
					num = 1;
				}
				else
				{
					reference3 = ref result;
					num = 2;
				}
			}
		}
	}
}
