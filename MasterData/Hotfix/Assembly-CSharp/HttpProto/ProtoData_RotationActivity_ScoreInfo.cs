using System;

namespace HttpProto;

[Serializable]
public class ProtoData_RotationActivity_ScoreInfo
{
	public int rdId;

	public int[] scoreList;

	public int historyScore;

	public int totalScore
	{
		get
		{
			if (scoreList != null)
			{
				int num = 0;
				for (int i = 0; i < scoreList.Length; i++)
				{
					num += scoreList[i];
				}
				return num;
			}
			return 0;
		}
	}
}
