using System.Text;
using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class ClientProcessStoreLogReliableSystem : ClientProcessReliableMsgBaseSystem<NotifyStoreLogS2CReliableMsg>
{
	protected override bool ProcessSingleReliableMsg(NotifyStoreLogS2CReliableMsg requestMsg)
	{
		Entity entity = PawnUtil.LocalPlayerEntity(GetWorld());
		if (entity == null)
		{
			return false;
		}
		if (entity.GetComponent<PlayerStoreComponent>() == null)
		{
			return false;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("[InGame][BDUtils] BDLog : ");
		stringBuilder.AppendLine("----------DemotionSet : ");
		for (int i = 0; i < requestMsg.DemotionSet.Count; i++)
		{
			stringBuilder.Append(requestMsg.DemotionSet.get_Item(i));
			stringBuilder.Append("; ");
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("----------NormalBDLst : ");
		for (int j = 0; j < requestMsg.NormalBDLst.Count; j++)
		{
			StoreBDLog storeBDLog = requestMsg.NormalBDLst.get_Item(j);
			stringBuilder.Append(storeBDLog.bdId);
			stringBuilder.Append("  ");
			stringBuilder.Append("recommand:");
			stringBuilder.Append(storeBDLog.recommand);
			stringBuilder.Append("  ");
			stringBuilder.Append("upWeight:");
			stringBuilder.Append(storeBDLog.upWeight);
			stringBuilder.Append("oriWeight:");
			stringBuilder.Append(storeBDLog.oriWeight);
			stringBuilder.Append("finalWeight:");
			stringBuilder.Append(storeBDLog.finalWeight);
			stringBuilder.Append(";  ");
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("----------RoleBDLst : ");
		for (int k = 0; k < requestMsg.RoleBDLst.Count; k++)
		{
			StoreBDLog storeBDLog2 = requestMsg.RoleBDLst.get_Item(k);
			stringBuilder.Append(storeBDLog2.bdId);
			stringBuilder.Append("  ");
			stringBuilder.Append("recommand:");
			stringBuilder.Append(storeBDLog2.recommand);
			stringBuilder.Append("  ");
			stringBuilder.Append("upWeight:");
			stringBuilder.Append(storeBDLog2.upWeight);
			stringBuilder.Append("oriWeight:");
			stringBuilder.Append(storeBDLog2.oriWeight);
			stringBuilder.Append("finalWeight:");
			stringBuilder.Append(storeBDLog2.finalWeight);
			stringBuilder.Append(";  ");
		}
		return true;
	}
}
