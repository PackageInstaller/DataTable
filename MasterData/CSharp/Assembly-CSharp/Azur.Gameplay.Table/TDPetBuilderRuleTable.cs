using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDPetBuilderRuleTable : TDBaseTable<TDPetBuilderRuleTable, TDPetBuilderRule, int>
{
	protected override string tableName => "pet_builder_rule";

	protected override string fingerprint => "e184c45ffa04a701a36d4dd97d8084a2";

	protected override TDPetBuilderRule OnGenData(TDPetBuilderRule data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "petBuilderId", 1 },
			{ "petDnaPoolId", 2 },
			{ "petDnaElitePoolId", 3 },
			{ "petDnaMutation", 4 }
		};
	}
}
