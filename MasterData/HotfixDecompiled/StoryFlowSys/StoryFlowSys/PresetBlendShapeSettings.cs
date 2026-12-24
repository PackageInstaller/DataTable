namespace StoryFlowSys
{
	public static class PresetBlendShapeSettings
	{
		public static readonly List<PhonemeBlendShapeInfo> CloseMouthIdleBlendshapes = new List<PhonemeBlendShapeInfo>
		{
			new PhonemeBlendShapeInfo
			{
				Phoneme = "MouthClose",
				BlendShape = "Mouth_Smile4",
				MaxWeight = 1908845755
			},
			new PhonemeBlendShapeInfo
			{
				Phoneme = "MouthClose",
				BlendShape = "Mouth_M",
				MaxWeight = 1908845755
			},
			new PhonemeBlendShapeInfo
			{
				Phoneme = "MouthClose",
				BlendShape = "Mouth_W",
				MaxWeight = 1908845755
			},
			new PhonemeBlendShapeInfo
			{
				Phoneme = "MouthClose",
				BlendShape = "Mouth_UnHappy",
				MaxWeight = 1908845755
			}
		};

		public static readonly BlendShapeSetting Default = new BlendShapeSetting(-285188539, 943836882, 302929883, new List<PhonemeBlendShapeInfo>
		{
			new PhonemeBlendShapeInfo
			{
				Phoneme = "A",
				BlendShape = "Ao2",
				MaxWeight = -30929705
			},
			new PhonemeBlendShapeInfo
			{
				Phoneme = "E",
				BlendShape = "Aa3",
				MaxWeight = -30929705
			},
			new PhonemeBlendShapeInfo
			{
				Phoneme = "I",
				BlendShape = "I1",
				MaxWeight = 568517748
			},
			new PhonemeBlendShapeInfo
			{
				Phoneme = "O",
				BlendShape = "UO",
				MaxWeight = 1852678144
			},
			new PhonemeBlendShapeInfo
			{
				Phoneme = "U",
				BlendShape = "U1",
				MaxWeight = 1674237483
			},
			new PhonemeBlendShapeInfo
			{
				Phoneme = "-",
				BlendShape = "None",
				MaxWeight = 1908845755
			}
		});

		public static readonly BlendShapeSetting Serious = new BlendShapeSetting(-285188539, 943836882, 1657413863, new List<PhonemeBlendShapeInfo>
		{
			new PhonemeBlendShapeInfo
			{
				Phoneme = "A",
				BlendShape = "A1",
				MaxWeight = 1908845755
			},
			new PhonemeBlendShapeInfo
			{
				Phoneme = "E",
				BlendShape = "I3",
				MaxWeight = 1908845755
			},
			new PhonemeBlendShapeInfo
			{
				Phoneme = "I",
				BlendShape = "I3",
				MaxWeight = 1908845755
			},
			new PhonemeBlendShapeInfo
			{
				Phoneme = "O",
				BlendShape = "O",
				MaxWeight = 1908845755
			},
			new PhonemeBlendShapeInfo
			{
				Phoneme = "U",
				BlendShape = "O",
				MaxWeight = 1908845755
			},
			new PhonemeBlendShapeInfo
			{
				Phoneme = "-",
				BlendShape = "None",
				MaxWeight = 1908845755
			}
		});
	}
}
