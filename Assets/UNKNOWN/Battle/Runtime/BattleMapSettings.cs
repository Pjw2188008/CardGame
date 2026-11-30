using System;
using System.Linq;
using UnityEngine;
namespace Unknown.Battle
{
    [CreateAssetMenu(menuName="UNKNOWN/Battle Map Settings")]
    public sealed class BattleMapSettings : ScriptableObject
    {
        public MapDefinition[] maps=MapDefinition.Defaults();
        [Header("Map backgrounds (Assets/Map)")]
        public Texture2D normalBackground,jokerBackground,diamondBackground,spadeBackground,heartBackground,clubBackground;
        [Header("Deck backs (Assets/CARD/CardBack)")]
        public Texture2D normalCardBack,jokerCardBack,diamondCardBack,spadeCardBack,heartCardBack,clubCardBack;
        [Header("Single-player node backs (Assets/CARD/CardBack)")]
        public Texture2D startNodeBack,bossNodeBack,augmentNodeBack,healNodeBack,shopNodeBack,eventNodeBack;
        [Header("Effect icons (Assets/ICON)")]
        public Texture2D jokerEffectIcon,diamondEffectIcon,spadeEffectIcon,heartEffectIcon,clubEffectIcon;
        [Header("Map music (Assets/Sound)")]
        public AudioClip clubMusic,diamondMusic,heartMusic,spadeMusic,jokerMusic;

        public AudioClip MusicFor(BattleMap map)
        {
            switch(map)
            {
                case BattleMap.Club: return clubMusic;
                case BattleMap.Diamond: return diamondMusic;
                case BattleMap.Heart: return heartMusic;
                case BattleMap.Spade: return spadeMusic;
                case BattleMap.JokerGame: return jokerMusic;
                default: return null;
            }
        }

        public Texture2D EffectIconFor(BattleMap map)
        {
            switch(map){
                case BattleMap.JokerGame:return jokerEffectIcon;
                case BattleMap.Diamond:return diamondEffectIcon;
                case BattleMap.Spade:return spadeEffectIcon;
                case BattleMap.Heart:return heartEffectIcon;
                case BattleMap.Club:return clubEffectIcon;
                default:return null;
            }
        }
        public Texture2D NodeCardBackFor(SingleStage stage)
        {
            Texture2D back;
            switch(stage.kind) {
                case SingleNodeKind.Start:back=startNodeBack;break;
                case SingleNodeKind.Boss:back=bossNodeBack;break;
                case SingleNodeKind.Augment:back=augmentNodeBack;break;
                case SingleNodeKind.Heal:back=healNodeBack;break;
                case SingleNodeKind.Shop:back=shopNodeBack;break;
                case SingleNodeKind.Event:back=eventNodeBack;break;
                default:return CardBackFor(stage.map);
            }
            return back!=null?back:CardBackFor(stage.map);
        }
        public Texture2D CardBackFor(BattleMap map)
        {
            switch(map) {
                case BattleMap.JokerGame:return jokerCardBack;
                case BattleMap.Diamond:return diamondCardBack;
                case BattleMap.Spade:return spadeCardBack;
                case BattleMap.Heart:return heartCardBack;
                case BattleMap.Club:return clubCardBack;
                default:return normalCardBack;
            }
        }
        public Texture2D BackgroundFor(BattleMap map)
        {
            switch(map) {
                case BattleMap.JokerGame:return jokerBackground;
                case BattleMap.Diamond:return diamondBackground;
                case BattleMap.Spade:return spadeBackground;
                case BattleMap.Heart:return heartBackground;
                case BattleMap.Club:return clubBackground;
                default:return normalBackground;
            }
        }
        public static MapDefinition[] LoadRules()
        {
            var asset=Resources.Load<BattleMapSettings>("BattleMapSettings");
            var result=asset==null ? MapDefinition.Defaults() : asset.maps;
            Validate(result); return result.Select(d=>d.Copy()).ToArray();
        }
        public static void Validate(MapDefinition[] maps)
        {
            if(maps==null || maps.Length!=6 || maps.Any(d=>d==null) || Enum.GetValues(typeof(BattleMap)).Cast<BattleMap>().Any(m=>maps.Count(d=>d.map==m)!=1)
                || maps.Any(d=>d.weight<0 || d.summonAttack<0 || d.summonHP<0 || d.summonDraw<0 || d.turnDamage<0 || d.turnWeaken<0 || d.turnHeal<0 || d.turnMana<0)
                || maps.Sum(d=>d.weight)!=10000 || maps.Single(d=>d.map==BattleMap.Normal).weight!=0
                || maps.Any(d=>MapDefinition.IsSuit(d.map) && d.suit!=(Suit)((int)d.map-2)))
                throw new InvalidOperationException("Battle Map Settings: 6개 맵(테스트용 Normal 포함), Normal 가중치 0, 전체 가중치 10000, 올바른 문양과 음수가 아닌 수치를 설정하세요.");
        }
    }
}
