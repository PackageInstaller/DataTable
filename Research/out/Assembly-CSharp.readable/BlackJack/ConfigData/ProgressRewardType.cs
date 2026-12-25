using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ProgressRewardType
{
	[OriginalName("ProgressRewardType_None")]
	ProgressRewardType_None,
	[OriginalName("ProgressRewardType_TearlessGateFaBaoFacultyTotalLevel")]
	ProgressRewardType_TearlessGateFaBaoFacultyTotalLevel,
	[OriginalName("ProgressRewardType_CrosswordSentence")]
	ProgressRewardType_CrosswordSentence
}
