# IPv4

- 10/12/2026 début veille
- jours d'activité :
  - 10/12
  - 11/12 
  - 12/12
  - 13/12
  - 14/12 note : l'octet du masque qui change : 100 % de la partie réseau, 256 - lui = bloc     ^2 = 128 – 64 – 32 – 16 – 8 – 4 – 2 – 1
  - 15/12 note : ne pas oublier le - 1 pour calculer le broadcast : réseau + bloc - 1
  - 16/12
  - 17/12
## bases par cœur :
 
## Puissances de 2
 
| n | 2ⁿ | n | 2ⁿ |
|---|-----|---|------|
| 0 | 1 | 9 | 512 |
| 1 | 2 | 10 | 1 024 |
| 2 | 4 | 11 | 2 048 |
| 3 | 8 | 12 | 4 096 |
| 4 | 16 | 13 | 8 192 |
| 5 | 32 | 14 | 16 384 |
| 6 | 64 | 15 | 32 768 |
| 7 | 128 | 16 | 65 536 |
| 8 | 256 | | |
 
## Les 8 valeurs du masque dans un octet
 
Masque + bloc = 256
 
| Bits pris | Calcul | Masque | Bloc | Bits libres |
|-----------|--------|--------|------|-------------|
| 1 | 128 | 128 | 128 | 7 |
| 2 | 128 + 64 | 192 | 64 | 6 |
| 3 | 192 + 32 | 224 | 32 | 5 |
| 4 | 224 + 16 | 240 | 16 | 4 |
| 5 | 240 + 8 | 248 | 8 | 3 |
| 6 | 248 + 4 | 252 | 4 | 2 |
| 7 | 252 + 2 | 254 | 2 | 1 |
| 8 | 254 + 1 | 255 | 1 | 0 |
 
## Quel octet coupé par le préfixe
 
| Préfixe | Octet coupé | Bits pris dans cet octet |
|---------|-------------|--------------------------|
| /8 | aucun (1 octet complet) | 0 |
| /9 à /15 | 2e | préfixe − 8 |
| /16 | aucun (2 octets complets) | 0 |
| /17 à /23 | 3e | préfixe − 16 |
| /24 | aucun (3 octets complets) | 0 |
| /25 à /31 | 4e | préfixe − 24 |
| /32 | aucun (4 octets complets) | 0 |

 
## Multiples à connaître
 
| Bloc | Multiples |
|------|------------------------|
| 8 | 0, 8, 16, 24, 32, 40, 48, 56, 64, 72, 80, 88, 96, 104, 112, 120, 128, 136, 144, 152, 160, 168, 176, 184, 192, 200, 208, 216, 224, 232, 240, 248 |
| 16 | 0, 16, 32, 48, 64, 80, 96, 112, 128, 144, 160, 176, 192, 208, 224, 240 |
| 32 | 0, 32, 64, 96, 128, 160, 192, 224 |
| 64 | 0, 64, 128, 192 |
| 128 | 0, 128 |
 
## Plages à reconnaître
 
| Plage | Préfixe | Usage |
|-------|---------|-------|
| 10.0.0.0 à 10.255.255.255 | 10.0.0.0/8 | privée |
| 172.16.0.0 à 172.31.255.255 | 172.16.0.0/12 | privée |
| 192.168.0.0 à 192.168.255.255 | 192.168.0.0/16 | privée |
| 127.0.0.0 à 127.255.255.255 | 127.0.0.0/8 | boucle locale (loopback) |
| 169.254.0.0 à 169.254.255.255 | 169.254.0.0/16 | APIPA (pas de DHCP) |
| 224.0.0.0 à 239.255.255.255 | 224.0.0.0/4 | multicast |
| toutes | 0.0.0.0/0 | route par défaut |
 
## Les classes
 
| Classe | 1er octet | Masque par défaut |
|--------|-----------|-------------------|
| A | 1 à 126 | /8 |
| B | 128 à 191 | /16 |
| C | 192 à 223 | /24 |
| D (multicast) | 224 à 239 | |
 
## Cas particuliers
 
| Préfixe | Adresses | Hôtes utilisables | À retenir |
|---------|----------|-------------------|-----------|
| /32 | 1 | 1 | une seule machine |
| /31 | 2 | 2 | lien point à point, ni réseau ni diffusion |
| /30 | 4 | 2 | lien entre deux routeurs |
| /0 | toutes | toutes | route par défaut |
 
## Hôtes utilisables par préfixe : dernier octet
 
| Préfixe | Masque | Bloc | Hôtes |
|---------|--------|------|-------|
| /24 | 255.255.255.0 | 256 | 254 |
| /25 | 255.255.255.128 | 128 | 126 |
| /26 | 255.255.255.192 | 64 | 62 |
| /27 | 255.255.255.224 | 32 | 30 |
| /28 | 255.255.255.240 | 16 | 14 |
| /29 | 255.255.255.248 | 8 | 6 |
| /30 | 255.255.255.252 | 4 | 2 |
 
## Les formules
 
| Quoi | Formule |
|------|---------|
| Bloc | 256 − masque de l'octet coupé, ou 2^(8 − bits pris) |
| Adresse réseau | plus grand multiple du bloc ≤ octet de l'IP, octets suivants à 0 |
| Adresse de diffusion | réseau + bloc − 1, octets suivants à 255 |
| Premier hôte | réseau + 1 |
| Dernier hôte | diffusion − 1 |
| Nombre d'hôtes | 2^(32 − préfixe) − 2 |
| Masque inversé (wildcard) | 255 − chaque octet du masque |
| Préfixe pour N hôtes | plus petit n tel que 2ⁿ − 2 ≥ N, puis préfixe = 32 − n |



