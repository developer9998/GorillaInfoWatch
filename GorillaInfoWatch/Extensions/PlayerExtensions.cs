using GorillaLibrary.Extensions;
using GorillaLibrary.Utilities;
using System;

namespace GorillaInfoWatch.Extensions;

public static class PlayerExtensions
{
    public static PlayerProfileResult GetAccountInfo(this NetPlayer netPlayer, Action<PlayerProfileResult> onAccountInfoRecieved) => PlayerUtility.GetPlayerProfile(netPlayer.UserId, onAccountInfoRecieved);

    public static string GetPlayerName(this NetPlayer player, bool limitLength = true)
    {
        bool isNamePermissionEnabled = KIDManager.CheckFeatureSettingEnabled(EKIDFeatures.Custom_Nametags);
        string nickName = player.NickName;
        string defaultName = player.DefaultName;

        string playerName = isNamePermissionEnabled ? ((string.IsNullOrEmpty(nickName) || string.IsNullOrWhiteSpace(nickName)) ? defaultName : nickName) : defaultName;
        return limitLength ? playerName.LimitLength(12) : playerName;
    }
}