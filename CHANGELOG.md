# Historique des versions

## À venir

Corrections de résultats erronés. Les signatures publiques ne changent pas, mais **certains résultats changent** :
relire cette liste avant de mettre à jour.

### Matrix

- `A + B`, `A - B` et `-A` renvoient une nouvelle matrice : ils ne modifient plus `A`. Un code qui comptait sur
  cette modification doit écrire `A = A + B` (ou `A += B`).
- `Floyd` ne modifie plus la matrice d'adjacence reçue.
- `GetFloydPath` renvoie tous les sommets du chemin, au lieu d'échouer dès qu'il y a un sommet intermédiaire.
- `DepthFirstSearch` ignore les arêtes absentes marquées +∞.
- `KroneckerDelta(i, j)` vaut 1 si i = j et 0 sinon (c'était l'inverse). `CreateChessboard` place donc bien
  un 1 en (1,1) quand `even` vaut `true`, comme documenté.
- `Permanent` est correct quand le développement se fait par une colonne, ou par une ligne contenant un zéro.
- `==` et `!=` acceptent `null`.
- `Equals` compare les valeurs et non plus les textes : +∞ et -∞ sont différents, et une matrice n'est plus égale
  à sa représentation textuelle.
- `ToColumnVectors` et `ToRowVectors` renvoient les vecteurs, au lieu d'échouer avec `IndexOutOfRangeException`.
- `IsPermutation` reconnaît les matrices de permutation (il renvoyait toujours `false` pour une matrice carrée).
- `InsertColumn` accepte une colonne plus longue ou plus courte que la matrice, et n'ajoute plus d'élément caché
  en bout de ligne. `HorizontalStack` suivi de `HorizontalFlip` donne donc le bon résultat.
- `InsertRow` n'ajoute plus de ligne cachée à la fin : `VerticalFlip` donne ensuite le bon résultat.
- `VerticalStack` empile bien les lignes des deux matrices.
- `HessenbergHouseholder` ne renvoie plus de `NaN` quand une sous-colonne est nulle (matrice diagonale, par exemple).
- `QRGivens` renvoie un Q et un R exacts pour toute matrice réelle, sans modifier la matrice de départ, et refuse une
  matrice complexe. `QRIterationHessenberg` converge donc vers les valeurs propres.

### Autres classes

- `Extensions.SegmentSegmentIntersection` : un contact à une extrémité compte toujours comme une intersection.
  Le résultat dépendait auparavant de l'orientation des segments.
- `Complex(string)` est implémenté : `"a+bi"`, `"a"` ou `"bi"`, avec un point décimal.
- `Complex.ToString(format)` garde le signe de la partie imaginaire négative.
- `Complex.Test` ne ralentit plus sur un long texte ; l'analyse est limitée à une seconde.
- `Numerics.AlmostEqual` : un infini n'est égal qu'à lui-même.
- `Point.GetHashCode` est cohérent avec l'égalité arrondie à 3 décimales.
